using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class AutoTranslator
{
    
    private static Dictionary<string, string> ptToEn = new()
    {
        { "pressione qualquer botão para começar...", "press any button to start..." },
        { "Novo jogo", "new game" },
        { "sair", "exit" },
        { "continuar", "resume" },

        { "dia1", "day1" },
        { "dia2", "day2" },
        { "dia3", "day3" },

         { "telefone", "telephone" },
        { "atender", "answer" },
        { "carro", "car" },

        { "pão de hamburguer", "hamburguer bread" },
        { "pão de cachorro quente", "hot-dog bread" },
        { "pão", "bread" },
        { "água", "water" },
        { "alface", "lettuce" },
        { "queijo", "cheese" },
        { "cerveja", "beer" },
        { "refri", "soda" },
        { "refrigerante", "soda" },

         { "carne", "meat" },
         { "carne embalada", "packaged meat" },
         { "carne crua", "raw meat" },
         { "carne grelhada", "grilled meat" },
         { "carne queimada", "burnt meat" },
         { "carne estragada", "spoiled meat" },

        { "salsicha", "sausage" },
        { "salsicha embalada", "packaged sausage" },
        { "salsicha crua", "raw salsicha" },
        { "salsicha grelhada", "grilled sausage" },
        { "salsicha queimada", "burnt sausage" },
        { "salsicha estragada", "spoiled sausage" },

        { "quadro de pedidos", "order form" },
        { "rádio", "radio" },
        { "sino", "bell" },
        { "faca", "knife" },
        { "grelha", "grill" },
        { "lixeira", "trash can" },
       
        { "abrir", "open" },
        { "fechar", "close" },

        { "porta faca", "knife holder" },
        { "dinheiro", "money" },
       
        { "falar", "speak" },


    };

    private static Dictionary<string, string> enToPt = new();

    static AutoTranslator()
    {
     
        foreach (var kv in ptToEn)
        {
            if (!enToPt.ContainsKey(kv.Value.ToLower()))
                enToPt.Add(kv.Value.ToLower(), kv.Key);
        }
    }

    public static string Translate(string text, LanguageManager.Language lang)
    {
        if (string.IsNullOrEmpty(text)) return text;

        string lowerText = text.ToLower();

    
        if (lang == LanguageManager.Language.English)
        {
            foreach (var kv in ptToEn)
            {
                if (Regex.IsMatch(lowerText, @"\b" + kv.Key + @"\b"))
                    text = Regex.Replace(text, kv.Key, kv.Value, RegexOptions.IgnoreCase);
            }
        }
       
        else
        {
            foreach (var kv in enToPt)
            {
                if (Regex.IsMatch(lowerText, @"\b" + kv.Key + @"\b"))
                    text = Regex.Replace(text, kv.Key, kv.Value, RegexOptions.IgnoreCase);
            }
        }

        return text;
    }
}
