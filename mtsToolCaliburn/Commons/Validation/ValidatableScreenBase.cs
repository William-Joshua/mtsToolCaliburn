using Caliburn.Micro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace mtsToolCaliburn.Commons.Validation
{
    /// <summary>
    /// 基于 INotifyDataErrorInfo 的统一表单校验基类（继承自 Caliburn.Micro Screen）：
    /// 业务表单只需在构造函数中声明规则（RequireNotEmpty / MatchRegex / RangeInt / RangeDouble / AddRule），
    /// 并在属性 setter 中调用 SetAndValidate，即可自动驱动 textbox-validation 在输入框下方实时高亮提示，无需弹窗打断。
    /// </summary>
    public abstract class ValidatableScreenBase : Screen, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<Func<string>>> _rules
            = new Dictionary<string, List<Func<string>>>(StringComparer.Ordinal);

        private readonly Dictionary<string, List<string>> _errors
            = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        public bool HasErrors
        {
            get { return _errors.Any(kv => kv.Value != null && kv.Value.Count > 0); }
        }

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return _errors.Values.SelectMany(x => x).ToList();
            }

            List<string> propErrors;
            return _errors.TryGetValue(propertyName, out propErrors) ? propErrors : null;
        }

        public string GetFirstError(string propertyName)
        {
            List<string> propErrors;
            if (_errors.TryGetValue(propertyName, out propErrors) && propErrors.Count > 0)
            {
                return propErrors[0];
            }
            return string.Empty;
        }

        #region 声明式规则注册 API
        protected void AddRule(string propertyName, Func<bool> isValidPredicate, string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(propertyName) || isValidPredicate == null)
            {
                return;
            }

            List<Func<string>> list;
            if (!_rules.TryGetValue(propertyName, out list))
            {
                list = new List<Func<string>>();
                _rules[propertyName] = list;
            }

            list.Add(() => isValidPredicate() ? null : errorMessage);
        }

        protected void RequireNotEmpty(string propertyName, Func<string> getter, string errorMessage)
        {
            AddRule(propertyName, () => !string.IsNullOrWhiteSpace(getter()), errorMessage);
        }

        protected void LengthBetween(string propertyName, Func<string> getter, int min, int max, string errorMessage)
        {
            AddRule(propertyName, () =>
            {
                string val = (getter() ?? string.Empty).Trim();
                return val.Length >= min && val.Length <= max;
            }, errorMessage);
        }

        protected void MatchRegex(string propertyName, Func<string> getter, string pattern, string errorMessage, bool allowEmpty = false)
        {
            Regex regex = new Regex(pattern, RegexOptions.Compiled);
            AddRule(propertyName, () =>
            {
                string val = (getter() ?? string.Empty).Trim();
                if (allowEmpty && string.IsNullOrEmpty(val)) return true;
                return regex.IsMatch(val);
            }, errorMessage);
        }

        protected void RangeInt(string propertyName, Func<string> getter, int min, int max, string errorMessage)
        {
            AddRule(propertyName, () =>
            {
                int v;
                return int.TryParse((getter() ?? string.Empty).Trim(), out v) && v >= min && v <= max;
            }, errorMessage);
        }

        protected void RangeDouble(string propertyName, Func<string> getter, double min, double max, string errorMessage)
        {
            AddRule(propertyName, () =>
            {
                double v;
                return double.TryParse((getter() ?? string.Empty).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                       && v >= min && v <= max;
            }, errorMessage);
        }
        #endregion

        #region 校验执行与属性变更联动
        protected bool SetAndValidate<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            NotifyOfPropertyChange(propertyName);
            ValidateProperty(propertyName);
            return true;
        }

        public bool ValidateProperty(string propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return true;
            }

            List<string> newErrors = new List<string>();
            List<Func<string>> propRules;
            if (_rules.TryGetValue(propertyName, out propRules))
            {
                foreach (Func<string> rule in propRules)
                {
                    string err = rule();
                    if (!string.IsNullOrEmpty(err))
                    {
                        newErrors.Add(err);
                    }
                }
            }

            if (newErrors.Count > 0)
            {
                _errors[propertyName] = newErrors;
            }
            else
            {
                _errors.Remove(propertyName);
            }

            OnErrorsChanged(propertyName);
            NotifyOfPropertyChange(() => HasErrors);
            return newErrors.Count == 0;
        }

        public bool ValidateAll()
        {
            bool allValid = true;
            foreach (string prop in _rules.Keys.ToList())
            {
                if (!ValidateProperty(prop))
                {
                    allValid = false;
                }
            }
            return allValid;
        }

        public void ClearErrors()
        {
            List<string> keys = _errors.Keys.ToList();
            _errors.Clear();
            foreach (string key in keys)
            {
                OnErrorsChanged(key);
            }
            NotifyOfPropertyChange(() => HasErrors);
        }

        private void OnErrorsChanged(string propertyName)
        {
            EventHandler<DataErrorsChangedEventArgs> handler = ErrorsChanged;
            if (handler != null)
            {
                handler(this, new DataErrorsChangedEventArgs(propertyName));
            }
        }
        #endregion
    }
}
