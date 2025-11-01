//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace PractiCode_2_HtmlSerializer
//{
//    internal class HtmlQuery
//    {
//        private readonly HtmlElement _root;

//        public HtmlQuery(HtmlElement root)
//        {
//            _root = root;
//        }

//        /// <summary>
//        /// חיפוש אלמנטים לפי CSS Selector בסיסי
//        /// תומך ב:
//        /// - שם תגית: "div"
//        /// - id: "#mydiv"
//        /// - class: ".class-name"
//        /// - שילוב: "div#mydiv.class1"
//        /// - descendant עם רווח: "div #mydiv .class-name"
//        /// </summary>
//        public List<HtmlElement> Query(string selector)
//        {
//            var parts = selector.Split(' ', StringSplitOptions.RemoveEmptyEntries);

//            IEnumerable<HtmlElement> current = new List<HtmlElement> { _root };

//            foreach (var part in parts)
//            {
//                current = current.SelectMany(e => FindMatchingDescendants(e, part));
//            }

//            return current.ToList();
//        }

//        /// <summary>
//        /// מחפש את כל הצאצאים (recursively) של אלמנט שמתאימים לחלק אחד מהselector
//        /// </summary>
//        private IEnumerable<HtmlElement> FindMatchingDescendants(HtmlElement element, string part)
//        {
//            List<HtmlElement> matches = new List<HtmlElement>();

//            void Traverse(HtmlElement e)
//            {
//                if (MatchesSelector(e, part))
//                    matches.Add(e);

//                foreach (var child in e.Children)
//                    Traverse(child);
//            }

//            Traverse(element);
//            return matches;
//        }

//        /// <summary>
//        /// בודק אם אלמנט מתאים לחלק אחד מה-selector (div#id.class1.class2)
//        /// </summary>
//        private bool MatchesSelector(HtmlElement element, string selectorPart)
//        {
//            string tag = null;
//            string id = null;
//            List<string> classes = new List<string>();

//            string temp = selectorPart;

//            // בדיקה ל-id
//            int idIndex = temp.IndexOf('#');
//            if (idIndex >= 0)
//            {
//                int end = temp.IndexOfAny(new char[] { '.' }, idIndex);
//                id = end >= 0 ? temp.Substring(idIndex + 1, end - idIndex - 1) : temp.Substring(idIndex + 1);
//                temp = temp.Substring(0, idIndex) + (end >= 0 ? temp.Substring(end) : "");
//            }

//            // בדיקה ל-class
//            int classIndex = temp.IndexOf('.');
//            if (classIndex >= 0)
//            {
//                classes = temp.Substring(classIndex + 1)
//                    .Split('.', StringSplitOptions.RemoveEmptyEntries)
//                    .ToList();
//                temp = temp.Substring(0, classIndex);
//            }

//            // מה שנשאר הוא שם תגית
//            if (!string.IsNullOrEmpty(temp))
//                tag = temp;

//            // בדיקה מול האלמנט
//            bool tagMatch = tag == null || string.Equals(element.Name, tag, StringComparison.OrdinalIgnoreCase);
//            bool idMatch = id == null || element.Id == id;
//            bool classesMatch = classes.All(c => element.Classes.Contains(c));

//            return tagMatch && idMatch && classesMatch;
//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.Linq;

namespace PractiCode_2_HtmlSerializer
{
    internal class HtmlQuery
    {
        private readonly HtmlElement _root;

        public HtmlQuery(HtmlElement root)
        {
            _root = root;
        }

        /// <summary>
        /// חיפוש אלמנטים לפי CSS Selector בסיסי
        /// מונע כפילויות באמצעות HashSet
        /// </summary>
        public List<HtmlElement> Query(string selector)
        {
            var parts = selector.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            IEnumerable<HtmlElement> current = new List<HtmlElement> { _root };

            // HashSet למניעת כפילויות
            var resultsSet = new HashSet<HtmlElement>();

            foreach (var part in parts)
            {
                // לכל חלק מחפש את האלמנטים שמתאימים
                current = current.SelectMany(e => FindMatchingDescendants(e, part));

                // הוסף ל-HashSet כדי למנוע כפילויות בין השלבים
                foreach (var elem in current)
                    resultsSet.Add(elem);

                // נמשיך עם התוצאות הנוכחיות בלבד לרמה הבאה
                current = resultsSet;
            }

            return resultsSet.ToList();
        }

        private IEnumerable<HtmlElement> FindMatchingDescendants(HtmlElement element, string part)
        {
            var matches = new List<HtmlElement>();

            void Traverse(HtmlElement e)
            {
                if (MatchesSelector(e, part))
                    matches.Add(e);

                foreach (var child in e.Children)
                    Traverse(child);
            }

            Traverse(element);
            return matches;
        }

        private bool MatchesSelector(HtmlElement element, string selectorPart)
        {
            string tag = null;
            string id = null;
            List<string> classes = new List<string>();

            string temp = selectorPart;

            int idIndex = temp.IndexOf('#');
            if (idIndex >= 0)
            {
                int end = temp.IndexOfAny(new char[] { '.' }, idIndex);
                id = end >= 0 ? temp.Substring(idIndex + 1, end - idIndex - 1) : temp.Substring(idIndex + 1);
                temp = temp.Substring(0, idIndex) + (end >= 0 ? temp.Substring(end) : "");
            }

            int classIndex = temp.IndexOf('.');
            if (classIndex >= 0)
            {
                classes = temp.Substring(classIndex + 1)
                    .Split('.', StringSplitOptions.RemoveEmptyEntries)
                    .ToList();
                temp = temp.Substring(0, classIndex);
            }

            if (!string.IsNullOrEmpty(temp))
                tag = temp;

            bool tagMatch = tag == null || string.Equals(element.Name, tag, StringComparison.OrdinalIgnoreCase);
            bool idMatch = id == null || element.Id == id;
            bool classesMatch = classes.All(c => element.Classes.Contains(c));

            return tagMatch && idMatch && classesMatch;
        }
    }
}

