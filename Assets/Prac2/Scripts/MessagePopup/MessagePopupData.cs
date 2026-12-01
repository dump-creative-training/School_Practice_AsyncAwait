namespace Prac2.MessagePopup
{
    public class MessagePopupData
    {
        public MessagePopupType PopupType { get; }
        public string Title { get; }
        public string Message { get; }
        public string OneButtonLabel { get; }
        public string TwoButtonLabel { get; }

        private MessagePopupData(MessagePopupType popupType, string title, string message, string oneButtonLabel, string twoButtonLabel = "")
        {
            PopupType = popupType;
            Title = title;
            Message = message;
            OneButtonLabel = oneButtonLabel;
            TwoButtonLabel = twoButtonLabel;
        }

        public static MessagePopupData CreateOneButtonData(string title, string message, string oneButtonLabel = "OK")
        {
            return new MessagePopupData(MessagePopupType.OneButtonPopup, title, message, oneButtonLabel);
        }

        public static MessagePopupData CreateTwoButtonData(string title, string message, string oneButtonLabel = "Yes", string twoButtonLabel = "No")
        {
            return new MessagePopupData(MessagePopupType.TwoButtonPopup, title, message, oneButtonLabel, twoButtonLabel);
        }
    }
}