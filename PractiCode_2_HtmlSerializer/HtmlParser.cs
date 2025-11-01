using System.Text.RegularExpressions;
using System.Linq;

namespace PractiCode_2_HtmlSerializer
{
    internal class HtmlParser
    {
        private static readonly Regex TagRegex =
            new(@"<(?<closing>/)?(?<tag>\w+)(?<attrs>[^>]*)>", RegexOptions.Compiled);

        private static readonly Regex AttrRegex =
            new(@"(?<key>\w+)=""(?<value>[^""]*)""", RegexOptions.Compiled);

        private readonly HtmlHelper htmlHelper;

        public HtmlParser(HtmlHelper helper)
        {
            htmlHelper = helper;
        }

        public HtmlElement Parse(string html)
        {
            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement current = root;

            int lastIndex = 0; // 🆕 מעקב אחרי מיקום אחרון בטקסט

            var matches = TagRegex.Matches(html);

            foreach (Match tagMatch in matches)
            {
                string tagName = tagMatch.Groups["tag"].Value.ToLower();
                string attrText = tagMatch.Groups["attrs"].Value;
                bool isClosing = tagMatch.Groups["closing"].Success;

                // 🆕 טקסט פנימי בין תגיות
                if (tagMatch.Index > lastIndex)
                {
                    string innerText = html.Substring(lastIndex, tagMatch.Index - lastIndex).Trim();
                    if (!string.IsNullOrEmpty(innerText))
                    {
                        current.InnerHtml = (current.InnerHtml ?? "") + innerText;
                    }
                }

                lastIndex = tagMatch.Index + tagMatch.Length;

                // אם זו תגית סוגרת - חוזרים אחורה בעץ
                if (isClosing)
                {
                    if (current.Parent != null)
                        current = current.Parent;
                    continue;
                }

                // אם לא תגית חוקית - דילוג
                if (!htmlHelper.AllTags.Contains(tagName))
                    continue;

                // יצירת אלמנט חדש
                var newElem = new HtmlElement { Name = tagName, Parent = current };

                // פירוק Attributes
                foreach (Match attr in AttrRegex.Matches(attrText))
                {
                    var key = attr.Groups["key"].Value;
                    var value = attr.Groups["value"].Value;
                    newElem.Attributes.Add((key, value));

                    if (key == "class")
                        newElem.Classes = value.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
                }

                // 🆕 עדכון Id
                var idAttr = newElem.Attributes.FirstOrDefault(a => a.Key == "id");
                if (!string.IsNullOrEmpty(idAttr.Value))
                    newElem.Id = idAttr.Value;

                // בדיקה אם התגית סוגרת את עצמה
                bool selfClosing =
                    attrText.TrimEnd().EndsWith("/")
                    || htmlHelper.SelfClosingTags.Contains(tagName);

                current.Children.Add(newElem);

                // אם לא self-closing - יורדים פנימה
                if (!selfClosing)
                    current = newElem;
            }

            // 🆕 טיפול בטקסט אחרי התגית האחרונה
            if (lastIndex < html.Length)
            {
                string tailText = html.Substring(lastIndex).Trim();
                if (!string.IsNullOrEmpty(tailText))
                    current.InnerHtml = (current.InnerHtml ?? "") + tailText;
            }

            return root;
        }
    }
}

