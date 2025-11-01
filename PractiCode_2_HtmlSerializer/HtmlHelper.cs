using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Text.Json;
namespace PractiCode_2_HtmlSerializer
{
    internal class HtmlHelper
    {// מאפיינים

        private static HtmlHelper? _instance;
        private static readonly object _lock = new object();


        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }
        
        // Constructor
        private HtmlHelper(string allTagsJsonPath, string selfClosingTagsJsonPath)
        {
            if (!File.Exists(allTagsJsonPath))
                throw new FileNotFoundException($"File not found: {allTagsJsonPath}");
            if (!File.Exists(selfClosingTagsJsonPath))
                throw new FileNotFoundException($"File not found: {selfClosingTagsJsonPath}");

            // קריאה מהקבצים
          AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText(allTagsJsonPath))
                      ?? Array.Empty<string>();

          SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText(selfClosingTagsJsonPath))
                               ?? Array.Empty<string>();
        }
        public static HtmlHelper GetInstance(string allTagsJsonPath, string selfClosingTagsJsonPath)
        {
            if (_instance == null)
            {
                lock (_lock) // Thread Safe ליתר ביטחון
                {
                    if (_instance == null)
                        _instance = new HtmlHelper(allTagsJsonPath, selfClosingTagsJsonPath);
                }
            }

            return _instance;
        }
    }
    /*אופן יצירת אוביקט מסוג המחלקה : var html = HtmlHelper.GetInstance("allTags.json", "selfClosingTags.json");*/
    //           ============= לא חובה ================


    // פונקציה לבדיקה אם תגית היא SelfClosing
    //public bool IsSelfClosing(string tag)
    //{
    //    return Array.Exists(SelfClosingTags, t => string.Equals(t, tag, StringComparison.OrdinalIgnoreCase));
    //}

    //// פונקציה להצגת כל התגיות (לבדיקה)
    //public void PrintAllTags()
    //{
    //    Console.WriteLine("All HTML tags:");
    //    foreach (var tag in AllTags)
    //    {
    //        Console.WriteLine(tag);
    //    }
    //}


}

