using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PractiCode_2_HtmlSerializer
{
    internal class HtmlElement
    {
        
        public string? Id { get; set; }
        public string Name { get; set; }
        public List<(string Key, string Value)> Attributes { get; set; } = new();
        public List<string> Classes { get; set; } = new();
        public string InnerHtml { get; set; }
        public HtmlElement? Parent { get; set; }
        public List<HtmlElement> Children { get; set; } = new();
        public IEnumerable<HtmlElement> Descendants()
        {
            var queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current;

                if (current.Children != null)
                {
                    foreach (var child in current.Children)
                    {
                        queue.Enqueue(child);
                    }
                }
            }
        }
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }
        //public static void FindBySelector(HtmlElement element, Selector selector, List<HtmlElement> results)
        //{
        //    if (element == null || selector == null)
        //        return;

        //    var descendants = element.Descendants().ToList();

        //    // מסננים לפי הסלקטור הנוכחי
        //    var matching = descendants.Where(e =>
        //        (selector.TagName == null || e.Name.Equals(selector.TagName, StringComparison.OrdinalIgnoreCase)) &&
        //        (selector.Id == null || e.Id == selector.Id) &&
        //        (selector.Classes.Count == 0 || selector.Classes.All(c => e.Classes.Contains(c)))
        //    ).ToList();

        //    if (selector.Child == null)
        //    {
        //        // אם זה הסלקטור האחרון
        //        results.AddRange(matching);
        //    }
        //    else
        //    {
        //        // רקורסיה על הסלקטור הבא
        //        foreach (var m in matching)
        //        {
        //            FindBySelector(m, selector.Child, results);
        //        }
        //    }
        //}
        /// <summary>
        /// חיפוש אלמנטים לפי Selector
        /// מונע כפילויות באמצעות HashSet
        /// </summary>
        public static void FindBySelector(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            if (element == null || selector == null) return;

            // מסננים לפי הסלקטור הנוכחי
            var matching = element.Descendants()
                .Where(e =>
                    (selector.TagName == null || e.Name.Equals(selector.TagName, StringComparison.OrdinalIgnoreCase)) &&
                    (selector.Id == null || e.Id == selector.Id) &&
                    (selector.Classes.Count == 0 || selector.Classes.All(c => e.Classes.Contains(c)))
                );

            if (selector.Child == null)
            {
                // הוספה ל-HashSet למניעת כפילויות
                foreach (var m in matching)
                {
                    results.Add(m);
                }
            }
            else
            {
                // רקורסיה על הסלקטור הבא
                foreach (var m in matching)
                {
                    FindBySelector(m, selector.Child, results);
                }
            }
        }
    }

    


}
/*Id
Name
Attributes (רשימה)
Classes (רשימה)
InnerHtml*/