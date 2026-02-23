using System.Net;

namespace assessment2.cs
{
class MyCookieCollection
        {
            private Dictionary<string, string> cookies = new Dictionary<string, string>();
            public string this[string key]
            {
                get
                {
                    if (cookies.ContainsKey(key))
                        return cookies[key];
                    else
                        return null;
                }
                set
                {
                    cookies[key] = value;
                }
            }
            public void PrintAllCookies()
            {
                foreach (var item in cookies)
                {
                    Console.WriteLine($"Name: {item.Key}, Value: {item.Value}");
                }
            }
        }
        class Program
        {
            static void Main()
            {
                MyCookieCollection cookies = new MyCookieCollection();

                cookies["username"] = "Mai";
                cookies["theme"] = "drak";

                Console.WriteLine("username: "+cookies["username"]);
                Console.WriteLine("theme:"+cookies["theme"]);



            cookies.PrintAllCookies();
            }
        }
    
}

