using UiPath.CodedWorkflows.DescriptorIntegration;

namespace _4.ObjectRepository
{
    public static class Descriptors
    {
        public static class Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener
        {
            static string _reference = "qvBM7NKIN0ScRDW5TgkNGg/9fYvHSuWIUOFLACJ_kK0bg";
            public static _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener.__Chrome_Stock_Screener_and_fundamental_analysi Chrome_Stock_Screener_and_fundamental_analysi { get; private set; } = new _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener.__Chrome_Stock_Screener_and_fundamental_analysi();
        }
    }
}

namespace _4._Implementation
{
    internal class ScreenDescriptorDefinition : IScreenDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
    }

    internal class ElementDescriptorDefinition : IElementDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
        public IElementDescriptor ParentElement { get; set; }
        public IElementDescriptor Element { get; set; }
    }

    namespace _Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi
    {
        public class ____2_73_437_Cr_ : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public ____2_73_437_Cr_(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "qvBM7NKIN0ScRDW5TgkNGg/1Ho9JzaBvEWNN5SoCkmT5A",
                    DisplayName = "₹ 2,73,437 Cr.",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi
    {
        public class ____9_786 : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public ____9_786(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "qvBM7NKIN0ScRDW5TgkNGg/_7MwRZ5i8E2E17Hdl6Bc7w",
                    DisplayName = "₹ 9,786",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi
    {
        public class __INPUT : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __INPUT(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "qvBM7NKIN0ScRDW5TgkNGg/Pc0ddaD3rEysCYTQ0uGOoQ",
                    DisplayName = "INPUT",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener
    {
        public class __Chrome_Stock_Screener_and_fundamental_analysi : IScreenDescriptor
        {
            public IScreenDescriptorDefinition GetDefinition()
            {
                return _screenDescriptor;
            }

            private readonly ScreenDescriptorDefinition _screenDescriptor;

            public __Chrome_Stock_Screener_and_fundamental_analysi()
            {
                _screenDescriptor = new ScreenDescriptorDefinition
                {
                    Reference = "qvBM7NKIN0ScRDW5TgkNGg/_wX5-bKo70GDg1TSrvwu8A",
                    DisplayName = "Chrome Stock Screener and fundamental analysi",
                    Screen = this
                };
                __2_73_437_Cr_ = new _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi.____2_73_437_Cr_(this, null);
                __9_786 = new _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi.____9_786(this, null);
                INPUT = new _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi.__INPUT(this, null);
            }

            public _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi.____2_73_437_Cr_ __2_73_437_Cr_ { get; private set; }
            public _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi.____9_786 __9_786 { get; private set; }
            public _Implementation._Chrome_Stock_Screener_and_fundamental_analysis_tool_for_Indian_stocks___Screener._Chrome_Stock_Screener_and_fundamental_analysi.__INPUT INPUT { get; private set; }
        }
    }
}