using System;
using System.Globalization;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 通用过滤条件求值器：支持文本、数值/金额、日期与枚举的智能比较。
    /// </summary>
    public static class FilterConditionEvaluator
    {
        public static bool Evaluate(object rawValue, FilterOperator op, string filterText)
        {
            string actualText = rawValue != null ? rawValue.ToString().Trim() : string.Empty;

            switch (op)
            {
                case FilterOperator.Contains:
                    return actualText.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;

                case FilterOperator.StartsWith:
                    return actualText.StartsWith(filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.EndsWith:
                    return actualText.EndsWith(filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.Equals:
                    int eqCompare;
                    if (TryCompareValues(actualText, filterText, out eqCompare))
                    {
                        return eqCompare == 0;
                    }
                    return string.Equals(actualText, filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.NotEquals:
                    int neCompare;
                    if (TryCompareValues(actualText, filterText, out neCompare))
                    {
                        return neCompare != 0;
                    }
                    return !string.Equals(actualText, filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.GreaterThan:
                    int gtCompare;
                    return TryCompareValues(actualText, filterText, out gtCompare) && gtCompare > 0;

                case FilterOperator.GreaterOrEqual:
                    int geCompare;
                    return TryCompareValues(actualText, filterText, out geCompare) && geCompare >= 0;

                case FilterOperator.LessThan:
                    int ltCompare;
                    return TryCompareValues(actualText, filterText, out ltCompare) && ltCompare < 0;

                case FilterOperator.LessOrEqual:
                    int leCompare;
                    return TryCompareValues(actualText, filterText, out leCompare) && leCompare <= 0;

                default:
                    return true;
            }
        }

        private static bool TryCompareValues(string actualText, string filterText, out int comparison)
        {
            decimal actualNum;
            decimal filterNum;
            if (TryParseNumber(actualText, out actualNum) && TryParseNumber(filterText, out filterNum))
            {
                comparison = actualNum.CompareTo(filterNum);
                return true;
            }

            DateTime actualDate;
            DateTime filterDate;
            if (DateTime.TryParse(actualText, CultureInfo.InvariantCulture, DateTimeStyles.None, out actualDate)
                && DateTime.TryParse(filterText, CultureInfo.InvariantCulture, DateTimeStyles.None, out filterDate))
            {
                comparison = actualDate.CompareTo(filterDate);
                return true;
            }

            comparison = string.Compare(actualText, filterText, StringComparison.OrdinalIgnoreCase);
            return true;
        }

        private static bool TryParseNumber(string input, out decimal result)
        {
            result = 0m;
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            string cleaned = input.Trim()
                .Replace("$", string.Empty)
                .Replace("¥", string.Empty)
                .Replace("€", string.Empty)
                .Replace(",", string.Empty);

            return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
        }
    }
}
