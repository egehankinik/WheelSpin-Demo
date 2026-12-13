namespace WheelOfFortune.UI.Common
{
    public static class UiElementNames
    {
        public static class Common
        {
            public const string VALUE_SUFFIX = "_value";
        }

        public static class Wheel
        {
            public const string SPIN_BUTTON_NAME = "ui_button_spin";
            public const string ANIMATION_ROOT_NAME = "ui_wheel_animation";
            public const string ROTATION_ROOT_NAME = "ui_wheel_rotation";
            public const string BASE_IMAGE_NAME = "ui_image_wheel_base_value";
            public const string INDICATOR_IMAGE_NAME = "ui_image_wheel_indicator_value";
            public const string SHINE_IMAGE_NAME = "ui_image_wheel_shine_value";
            public const string TITLE_TEXT_NAME = "ui_text_wheel_title_value";
            public const string SUBTITLE_TEXT_NAME = "ui_text_wheel_subtitle_value";
        }

        public static class WheelSlice
        {
            public const string ICON_IMAGE_NAME = "ui_image_wheel_slice_icon_value";
            public const string AMOUNT_TEXT_NAME = "ui_text_wheel_slice_amount_value";
        }

        public static class ZoneBar
        {
            public const string CONTENT_NAME = "ui_zone_bar_content";
            public const string CURRENT_FRAME_NAME = "ui_image_zone_current_frame_value";
        }

        public static class ZoneCell
        {
            public const string NUMBER_TEXT_NAME = "ui_text_zone_number_value";
        }

        public static class RewardPanel
        {
            public const string EXIT_BUTTON_NAME = "ui_button_exit";
            public const string ROW_CONTAINER_NAME = "ui_reward_panel_content";
        }

        public static class RewardRow
        {
            public const string ANIMATION_ROOT_NAME = "ui_reward_row_animation";
            public const string ICON_IMAGE_NAME = "ui_image_reward_row_icon_value";
            public const string AMOUNT_TEXT_NAME = "ui_text_reward_row_amount_value";
        }

        public static class BombPopup
        {
            public const string CONTENT_NAME = "ui_popup_bomb_content";
            public const string GIVE_UP_BUTTON_NAME = "ui_button_bomb_give_up";
            public const string REVIVE_BUTTON_NAME = "ui_button_bomb_revive";
            public const string REVIVE_COST_TEXT_NAME = "ui_text_bomb_revive_cost_value";
        }

        public static class CollectedPopup
        {
            public const string CONTENT_NAME = "ui_popup_collected_content";
            public const string RESTART_BUTTON_NAME = "ui_button_collected_restart";
            public const string BALANCE_TEXT_NAME = "ui_text_collected_balance_value";
            public const string SUMMARY_CONTAINER_NAME = "ui_collected_summary_content";
        }
    }
}
