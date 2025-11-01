using System;
using System.Collections.Generic;
using System.Linq;

namespace PractiCode_2_HtmlSerializer
{
    internal class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();

        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        /// <summary>
        /// ממיר מחרוזת של שאילתה (CSS-like) לעץ של Selector
        /// </summary>
        /// <param name="query">לדוגמה: "div #mydiv .class-name"</param>
        public static Selector FromString(string query, string[] validHtmlTags)
        {
            // פיצול לפי רווחים => כל חלק מייצג רמה בעץ
            var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Selector root = null;
            Selector current = null;

            foreach (var level in levels)
            {
                var selector = new Selector();

                // נתחיל לפרק את המחרוזת לפי # ו-. 
                string temp = level;

                // id
                int idIndex = temp.IndexOf('#');
                if (idIndex >= 0)
                {
                    int end = temp.IndexOf('.', idIndex);
                    selector.Id = end >= 0 ? temp.Substring(idIndex + 1, end - idIndex - 1) : temp.Substring(idIndex + 1);
                    temp = temp.Substring(0, idIndex) + (end >= 0 ? temp.Substring(end) : "");
                }

                // class
                int classIndex = temp.IndexOf('.');
                if (classIndex >= 0)
                {
                    selector.Classes = temp.Substring(classIndex + 1)
                        .Split('.', StringSplitOptions.RemoveEmptyEntries)
                        .ToList();
                    temp = temp.Substring(0, classIndex);
                }

                // tag name
                if (!string.IsNullOrEmpty(temp) && validHtmlTags.Contains(temp, StringComparer.OrdinalIgnoreCase))
                {
                    selector.TagName = temp;
                }

                // אם זה האובייקט הראשון, הוא השורש
                if (root == null)
                {
                    root = selector;
                    current = root;
                }
                else
                {
                    // יצירת קשר היררכי
                    current.Child = selector;
                    selector.Parent = current;
                    current = selector;
                }
            }

            return root;
        }
    }
}

