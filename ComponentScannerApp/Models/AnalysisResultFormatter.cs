namespace ComponentScannerApp.Models
{
    public static class AnalysisResultFormatter
    {
        public static string FormatComponentAnalysis(IEnumerable<KeyValuePair<string, float>> results)
        {
            if (results == null || !results.Any())
            {
                return "Nincs eredmény.";
            }

            var topResult = results.OrderByDescending(x => x.Value).First();
            var percentage = topResult.Value * 100;

            var componentNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "CPU", "processzor" },
                { "GPU", "videokártya" },
                { "HDD", "merevlemez" },
                { "MOTHERBOARD", "alaplap" },
                { "PSU", "tápegység" },
                { "RAM", "memória" },
                { "SSD", "SSD meghajtó" }
            };

            var componentName = componentNames.TryGetValue(topResult.Key, out var hungarianName)
                ? hungarianName
                : topResult.Key;

            string message;
            if (percentage >= 50)
            {
                message = $"Ez itt valószínűleg egy {componentName}.\n\nBizonyosság: {percentage:F1}%";
            }
            else
            {
                message = $"Nem biztos, de lehet, hogy ez egy {componentName}.\n\nBizonyosság: {percentage:F1}%";
            }

            return message;
        }

        public static string FormatDamageAnalysis(IEnumerable<KeyValuePair<string, float>> results, string? identifiedComponent)
        {
            if (results == null || !results.Any())
            {
                return "Nincs eredmény.";
            }

            var topResult = results.OrderByDescending(x => x.Value).First();
            var percentage = topResult.Value * 100;

            if (topResult.Key.StartsWith("Not", StringComparison.OrdinalIgnoreCase) ||
                topResult.Key.StartsWith("NOT", StringComparison.OrdinalIgnoreCase))
            {
                return $"Nincs észlelhető sérülés.\n\nBizonyosság: {percentage:F1}%\n\nAz alkatrész sértetlennek tűnik.";
            }

            var problemNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "BENT PIN", "meghajlott vagy eltört lába" },
                { "BLOWN CAPACITOR", "kiégett vagy felpúposodott kondenzátora" },
                { "BURN MARK", "égési nyoma" },
                { "BROKEN RAM SLOT", "sérült RAM foglalata" }
            };

            var suggestions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "BENT PIN", "Javasolt megoldás: Óvatosan egyenesítsd ki a lábakat egy csipesszel vagy tűvel. Ügyelj, hogy ne törjenek le! Ha le van törve ne add fel, előfordulhat hogy nem létfontosságú láb tört le és továbbra is gond nélkül működik az alkatrész!" },
                { "BLOWN CAPACITOR", "Javasolt megoldás: A kondenzátort mindenképp, ki kell cserélni, fordulj szakemberhez, vagy cseréld ki az alkatrészt!" },
                { "BURN MARK", "Javasolt megoldás: Ellenőrizd a környező alkatrészeket is. Ha csak felületi az égési nyom, tisztítsd meg. Súlyosabb esetben ki kell cserélni az alkatrészt!" },
                { "BROKEN RAM SLOT", "Javasolt megoldás: Ellenőrizd, hogy a rögzítő klip rendben vannek-e a foglalat tüskéi nem sérültek-e. Ha a klip letört, próbálj másik foglalatot használni. Ha a tüskék sérültek, itt is próbáld meg a másik foglalatot, ha az se működik, sajnos szakszerű javítás vagy alaplapcsere szükséges!" }
            };

            var problemName = problemNames.TryGetValue(topResult.Key, out var hungarianProblem)
                ? hungarianProblem
                : topResult.Key.ToLower();

            var suggestion = suggestions.TryGetValue(topResult.Key, out var advice)
                ? $"\n\n{advice}"
                : "";

            string message;
            if (percentage >= 50)
            {
                message = $"Valószínűleg {problemName} van.\n\nBizonyosság: {percentage:F1}%{suggestion}";
            }
            else
            {
                message = $"Nem biztos, de lehet, hogy {problemName} van.\n\nBizonyosság: {percentage:F1}%{suggestion}";
            }

            return message;
        }
    }
}