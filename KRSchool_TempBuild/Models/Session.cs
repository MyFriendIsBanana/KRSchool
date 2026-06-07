namespace KRSCHOOL
{
    public static class Session
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentRole { get; set; } // 'Адміністратор', 'Вчитель', 'Учень'
        public static int? AssociatedTeacherId { get; set; }
        public static int? AssociatedStudentId { get; set; }
        public static int? AssociatedParentId { get; set; }
    }
}
