using MahApps.Metro.IconPacks;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace mtsToolCaliburn.Commons
{
    public enum InputValidationState
    {
        None = 0,
        Success = 1,
        Warning = 2,
        Error = 3
    }

    /// <summary>
    /// 通用 TextBox 附加属性与输入行为：
    /// 支持纯数字/小数/负数限制、前后置图标、前后置单位文本、内置复选框联动、校验状态提示与一键清空。
    /// </summary>
    public static class TextBoxAssist
    {
        #region Clear Command
        public static readonly ICommand ClearTextCommand = new RelayClearCommand();

        private sealed class RelayClearCommand : ICommand
        {
            public event EventHandler CanExecuteChanged { add { } remove { } }
            public bool CanExecute(object parameter) => parameter is TextBox;
            public void Execute(object parameter)
            {
                TextBox tb = parameter as TextBox;
                if (tb != null && !tb.IsReadOnly && tb.IsEnabled)
                {
                    tb.Clear();
                    tb.Focus();
                }
            }
        }
        #endregion

        #region NumericOnly / AllowDecimal / AllowNegative
        public static readonly DependencyProperty NumericOnlyProperty =
            DependencyProperty.RegisterAttached(
                "NumericOnly",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false, OnNumericOnlyChanged));

        public static bool GetNumericOnly(DependencyObject obj) => (bool)obj.GetValue(NumericOnlyProperty);
        public static void SetNumericOnly(DependencyObject obj, bool value) => obj.SetValue(NumericOnlyProperty, value);

        public static readonly DependencyProperty AllowDecimalProperty =
            DependencyProperty.RegisterAttached(
                "AllowDecimal",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static bool GetAllowDecimal(DependencyObject obj) => (bool)obj.GetValue(AllowDecimalProperty);
        public static void SetAllowDecimal(DependencyObject obj, bool value) => obj.SetValue(AllowDecimalProperty, value);

        public static readonly DependencyProperty AllowNegativeProperty =
            DependencyProperty.RegisterAttached(
                "AllowNegative",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static bool GetAllowNegative(DependencyObject obj) => (bool)obj.GetValue(AllowNegativeProperty);
        public static void SetAllowNegative(DependencyObject obj, bool value) => obj.SetValue(AllowNegativeProperty, value);

        private static void OnNumericOnlyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextBox textBox = d as TextBox;
            if (textBox == null)
            {
                return;
            }

            if ((bool)e.NewValue)
            {
                InputMethod.SetIsInputMethodEnabled(textBox, false);
                textBox.PreviewTextInput += OnNumericPreviewTextInput;
                textBox.PreviewKeyDown += OnNumericPreviewKeyDown;
                DataObject.AddPastingHandler(textBox, OnNumericPasting);
            }
            else
            {
                InputMethod.SetIsInputMethodEnabled(textBox, true);
                textBox.PreviewTextInput -= OnNumericPreviewTextInput;
                textBox.PreviewKeyDown -= OnNumericPreviewKeyDown;
                DataObject.RemovePastingHandler(textBox, OnNumericPasting);
            }
        }

        private static void OnNumericPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private static void OnNumericPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null)
            {
                return;
            }

            string proposed = GetProposedText(textBox, e.Text);
            if (!IsValidNumericText(proposed, GetAllowDecimal(textBox), GetAllowNegative(textBox)))
            {
                e.Handled = true;
            }
        }

        private static void OnNumericPasting(object sender, DataObjectPastingEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null)
            {
                return;
            }

            if (!e.DataObject.GetDataPresent(DataFormats.Text))
            {
                e.CancelCommand();
                return;
            }

            string pasted = Convert.ToString(e.DataObject.GetData(DataFormats.Text), CultureInfo.InvariantCulture) ?? string.Empty;
            string proposed = GetProposedText(textBox, pasted);
            if (!IsValidNumericText(proposed, GetAllowDecimal(textBox), GetAllowNegative(textBox)))
            {
                e.CancelCommand();
            }
        }

        private static string GetProposedText(TextBox textBox, string newText)
        {
            string current = textBox.Text ?? string.Empty;
            int selStart = textBox.SelectionStart;
            int selLen = textBox.SelectionLength;
            if (selLen > 0 && selStart + selLen <= current.Length)
            {
                current = current.Remove(selStart, selLen);
            }
            if (selStart > current.Length)
            {
                selStart = current.Length;
            }
            return current.Insert(selStart, newText ?? string.Empty);
        }

        private static bool IsValidNumericText(string text, bool allowDecimal, bool allowNegative)
        {
            if (string.IsNullOrEmpty(text))
            {
                return true;
            }

            bool hasDecimal = false;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (ch >= '0' && ch <= '9')
                {
                    continue;
                }

                if (ch == '-' && allowNegative && i == 0)
                {
                    continue;
                }

                if (ch == '.' && allowDecimal && !hasDecimal)
                {
                    hasDecimal = true;
                    continue;
                }

                return false;
            }

            return true;
        }
        #endregion

        #region Icons & Addons
        public static readonly DependencyProperty LeadingIconProperty =
            DependencyProperty.RegisterAttached(
                "LeadingIcon",
                typeof(PackIconMaterialKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(PackIconMaterialKind.None));

        public static PackIconMaterialKind GetLeadingIcon(DependencyObject obj) => (PackIconMaterialKind)obj.GetValue(LeadingIconProperty);
        public static void SetLeadingIcon(DependencyObject obj, PackIconMaterialKind value) => obj.SetValue(LeadingIconProperty, value);

        public static readonly DependencyProperty TrailingIconProperty =
            DependencyProperty.RegisterAttached(
                "TrailingIcon",
                typeof(PackIconMaterialKind),
                typeof(TextBoxAssist),
                new PropertyMetadata(PackIconMaterialKind.None));

        public static PackIconMaterialKind GetTrailingIcon(DependencyObject obj) => (PackIconMaterialKind)obj.GetValue(TrailingIconProperty);
        public static void SetTrailingIcon(DependencyObject obj, PackIconMaterialKind value) => obj.SetValue(TrailingIconProperty, value);

        public static readonly DependencyProperty LeadingTextProperty =
            DependencyProperty.RegisterAttached(
                "LeadingText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(string.Empty));

        public static string GetLeadingText(DependencyObject obj) => (string)obj.GetValue(LeadingTextProperty);
        public static void SetLeadingText(DependencyObject obj, string value) => obj.SetValue(LeadingTextProperty, value);

        public static readonly DependencyProperty TrailingTextProperty =
            DependencyProperty.RegisterAttached(
                "TrailingText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(string.Empty));

        public static string GetTrailingText(DependencyObject obj) => (string)obj.GetValue(TrailingTextProperty);
        public static void SetTrailingText(DependencyObject obj, string value) => obj.SetValue(TrailingTextProperty, value);

        public static readonly DependencyProperty ShowClearButtonProperty =
            DependencyProperty.RegisterAttached(
                "ShowClearButton",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(false));

        public static bool GetShowClearButton(DependencyObject obj) => (bool)obj.GetValue(ShowClearButtonProperty);
        public static void SetShowClearButton(DependencyObject obj, bool value) => obj.SetValue(ShowClearButtonProperty, value);
        #endregion

        #region CheckBox Addon
        public static readonly DependencyProperty IsCheckedProperty =
            DependencyProperty.RegisterAttached(
                "IsChecked",
                typeof(bool),
                typeof(TextBoxAssist),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static bool GetIsChecked(DependencyObject obj) => (bool)obj.GetValue(IsCheckedProperty);
        public static void SetIsChecked(DependencyObject obj, bool value) => obj.SetValue(IsCheckedProperty, value);

        public static readonly DependencyProperty CheckBoxTextProperty =
            DependencyProperty.RegisterAttached(
                "CheckBoxText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(string.Empty));

        public static string GetCheckBoxText(DependencyObject obj) => (string)obj.GetValue(CheckBoxTextProperty);
        public static void SetCheckBoxText(DependencyObject obj, string value) => obj.SetValue(CheckBoxTextProperty, value);

        public static readonly DependencyProperty DisableWhenUncheckedProperty =
            DependencyProperty.RegisterAttached(
                "DisableWhenUnchecked",
                typeof(bool),
                typeof(TextBoxAssist),
                new PropertyMetadata(true));

        public static bool GetDisableWhenUnchecked(DependencyObject obj) => (bool)obj.GetValue(DisableWhenUncheckedProperty);
        public static void SetDisableWhenUnchecked(DependencyObject obj, bool value) => obj.SetValue(DisableWhenUncheckedProperty, value);
        #endregion

        #region Validation State & Helper Text
        public static readonly DependencyProperty ValidationStateProperty =
            DependencyProperty.RegisterAttached(
                "ValidationState",
                typeof(InputValidationState),
                typeof(TextBoxAssist),
                new PropertyMetadata(InputValidationState.None));

        public static InputValidationState GetValidationState(DependencyObject obj) => (InputValidationState)obj.GetValue(ValidationStateProperty);
        public static void SetValidationState(DependencyObject obj, InputValidationState value) => obj.SetValue(ValidationStateProperty, value);

        public static readonly DependencyProperty HelperTextProperty =
            DependencyProperty.RegisterAttached(
                "HelperText",
                typeof(string),
                typeof(TextBoxAssist),
                new PropertyMetadata(string.Empty));

        public static string GetHelperText(DependencyObject obj) => (string)obj.GetValue(HelperTextProperty);
        public static void SetHelperText(DependencyObject obj, string value) => obj.SetValue(HelperTextProperty, value);
        #endregion
    }
}
