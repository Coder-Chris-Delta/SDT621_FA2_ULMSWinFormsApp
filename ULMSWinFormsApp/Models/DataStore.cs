using System;
using System.Collections.Generic;
using System.Text;

namespace ULMSWinFormsApp.Models
{
    public static class DataStore
    {
        public static Dictionary<string, MarkRecord> Marks = new Dictionary<string, MarkRecord>();
        public static Dictionary<string, Enrollment> Enrollments = new Dictionary<string, Enrollment>();
        public static Dictionary<string, Student> Students = new Dictionary<string, Student>();
    }
}
