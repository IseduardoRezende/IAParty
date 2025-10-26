namespace IAParty.UI.Models
{
    public class ComboBoxItemData
    {
        public string DisplayText { get; set; }
        
        public object Value { get; set; }

        public ComboBoxItemData(string displayText, object value)
        {
            DisplayText = displayText;
            Value = value;
        }

        public override string ToString()
        {
            return DisplayText; 
        }
    }
}
