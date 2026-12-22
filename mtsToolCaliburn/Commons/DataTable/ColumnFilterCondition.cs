namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 独立过滤行支持的条件运算符（对标 DevExpress Auto Filter Row）。
    /// </summary>
    public enum FilterOperator
    {
        Contains,
        Equals,
        NotEquals,
        StartsWith,
        EndsWith,
        GreaterThan,
        GreaterOrEqual,
        LessThan,
        LessOrEqual
    }

    /// <summary>
    /// 单列过滤条件（可由内存提供器直接计算，也可序列化后提交给 WebAPI 服务端过滤）。
    /// </summary>
    public class ColumnFilterCondition
    {
        public string FieldName { get; set; }
        public FilterOperator Operator { get; set; }
        public string Value { get; set; }

        public ColumnFilterCondition()
        {
        }

        public ColumnFilterCondition(string fieldName, FilterOperator filterOperator, string value)
        {
            FieldName = fieldName;
            Operator = filterOperator;
            Value = value;
        }
    }
}
