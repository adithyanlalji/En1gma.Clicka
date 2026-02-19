using AutoClicker.Enums;

namespace AutoClicker.Models
{
    public class AutoClickerSettings
    {
        // legacy timing fields (no longer used in new UI but kept for compatibility)
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
        public int Milliseconds { get; set; }

        // new properties to drive the EN1GMA clickers
        public int LeftClickCps { get; set; } = 100;            // clicks per second (1..100)
        public bool UseRightClicker { get; set; } = false;    // optional second clicker
        public int RightClickCps { get; set; } = 100;           // clicks per second for right clicker

        // old options retained but hidden from UI
        public MouseButton SelectedMouseButton { get; set; }
        public MouseAction SelectedMouseAction { get; set; }
        public RepeatMode SelectedRepeatMode { get; set; }
        public LocationMode SelectedLocationMode { get; set; }
        public int PickedXValue { get; set; }
        public int PickedYValue { get; set; }
        public int SelectedTimesToRepeat { get; set; }
    }
}
