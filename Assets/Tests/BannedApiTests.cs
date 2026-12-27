using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class BannedApiTests
{
    private static readonly (string ad, string desen)[] YasakliKullanimlar =
    {
        ("Stack<T>", @"\bStack\s*<"),
        ("System.Collections.Stack", @"\bnew\s+(?:System\.Collections\.)?Stack\s*\("),
        ("Queue<T>", @"\bQueue\s*<"),
        ("System.Collections.Queue", @"\bnew\s+(?:System\.Collections\.)?Queue\s*\("),
        ("LinkedList<T>", @"\bLinkedList\s*<"),
        ("PriorityQueue<T>", @"\bPriorityQueue\s*<"),
        ("Array.Sort", @"\bArray\.Sort\s*\("),
        ("List.Sort / .Sort()", @"(?<!\bArray)\.Sort\s*\("),
        ("OrderBy / OrderByDescending", @"\bOrderBy(?:Descending)?\s*\("),
        ("System.Linq", @"\busing\s+System\.Linq\s*;")
    };

    [Test]
    public void ScriptKlasorunde_YasakliKoleksiyonYok()
    {
        string scriptKlasoru = Path.Combine(Application.dataPath, "Script");
        Assert.That(Directory.Exists(scriptKlasoru), Is.True, "Assets/Script klasoru bulunamadi: " + scriptKlasoru);

        string[] dosyalar = Directory.GetFiles(scriptKlasoru, "*.cs", SearchOption.AllDirectories);
        Assert.That(dosyalar.Length, Is.GreaterThan(0), "Assets/Script icinde .cs dosyasi bulunamadi.");

        StringBuilder hatalar = new StringBuilder();

        foreach (string dosya in dosyalar)
        {
            string hamKod = File.ReadAllText(dosya);
            string yorumsuzKod = YorumlariTemizle(hamKod);
            string[] satirlar = yorumsuzKod.Split('\n');
            string dosyaAdi = Path.GetFileName(dosya);

            for (int i = 0; i < satirlar.Length; i++)
            {
                string satir = satirlar[i];
                foreach ((string ad, string desen) in YasakliKullanimlar)
                {
                    if (Regex.IsMatch(satir, desen))
                    {
                        hatalar.AppendLine($"{dosyaAdi} (satir {i + 1}): {ad} -> {satir.Trim()}");
                    }
                }
            }
        }

        Assert.That(hatalar.Length, Is.EqualTo(0), "Yasakli API kullanimi bulundu:\n" + hatalar);
    }

    private static string YorumlariTemizle(string kod)
    {
        // Satir numaralarini bozmamak icin blok yorumlardaki yeni satirlari korur.
        string bloksuz = Regex.Replace(kod, @"/\*[\s\S]*?\*/", m =>
            Regex.Replace(m.Value, @"[^\r\n]", " "));
        return Regex.Replace(bloksuz, @"//[^\r\n]*", string.Empty);
    }
}