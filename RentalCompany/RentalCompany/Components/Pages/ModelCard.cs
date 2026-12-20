namespace RentalCompany.Components.Pages;

// Dane redakcyjne powiązane z nazwą i producentem. Identyfikatory są różne w różnych bazach.
// Ceny, opisy egzemplarzy oraz dostępność zawsze pochodzą z usług aplikacji.
public sealed record ModelCard(int Index, string Brand, string Name, string Introduction,
    string Heading, string Note, string SourceName, string SourceUrl, (string Label, string Value)[] Facts)
{
    internal string Image => $"/obieg/{Index}.webp";
    internal string Title => Name.StartsWith(Brand + " ", StringComparison.OrdinalIgnoreCase)
        ? Name : $"{Brand} {Name}";

    internal static ModelCard? Find(string brand, string name) =>
        Cards.FirstOrDefault(c => c.Brand.Equals(brand.Trim(), StringComparison.OrdinalIgnoreCase)
            && c.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

    // Zamówienie w DTO nie zawiera producenta. Pokazujemy tylko poglądowe miniatury
    // dla jednoznacznych nazw, bez przypisywania parametrów ani cen.
    internal static string? Illustration(string name)
    {
        var matches = Cards.Where(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Take(2).ToArray();
        return matches.Length == 1 ? matches[0].Image : CategoryImage(name);
    }

    // Miniatura rodziny sprzętu. Dokładne dane i 3D są zarezerwowane dla zgodnych modeli.
    internal static string? CategoryImage(string category)
    {
        var family = category.Split(" – ", 2)[0].Trim();
        return FamilyImages.GetValueOrDefault(family);
    }

    private static readonly Dictionary<string, string> FamilyImages = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Kosiarki"] = "/obieg/0.webp",
        ["Wiertarki"] = "/obieg/1.webp",
        ["Szlifierki"] = "/obieg/2.webp",
        ["Piły"] = "/obieg/3.webp",
        ["Rusztowania"] = "/obieg/4.webp",
        ["Drabiny"] = "/obieg/5.webp",
        ["Myjki ciśnieniowe"] = "/obieg/6.webp",
        ["Odkurzacze przemysłowe"] = "/obieg/7.webp",
        ["Agregaty prądotwórcze"] = "/obieg/8.webp",
        ["Betoniarki"] = "/obieg/9.webp",
        ["Zagęszczarki"] = "/obieg/10.webp",
        ["Nagrzewnice"] = "/obieg/11.webp",
        ["Osuszacze"] = "/obieg/12.webp",
        ["Kompresory"] = "/obieg/13.webp",
        ["Spawarki"] = "/obieg/14.webp",
        ["Glebogryzarki"] = "/obieg/15.webp",
        ["Nożyce do żywopłotu"] = "/obieg/16.webp",
        ["Dmuchawy do liści"] = "/obieg/17.webp",
        ["Przyczepy"] = "/obieg/18.webp",
        ["Lasery budowlane"] = "/obieg/19.webp",
    };

    private static readonly ModelCard[] Cards =
    [
        new(0, "Honda", "HRX 476",
            "Napęd pomaga prowadzić kosiarkę po większym trawniku. Wysokość cięcia dopasujesz do długości trawy.",
            "Przykładowy wariant", "Podane wartości dotyczą wersji HY. Potwierdź wariant napędu przy odbiorze.",
            "Honda HRX 476 HY", "https://store.honda.co.uk/p/hrx476-hy-47cm-variable-speed-petrol-lawn-mower/11251544/",
            [("Szerokość koszenia", "47 cm"), ("Wysokość cięcia", "25–79 mm"), ("Regulacja", "7 pozycji")]),
        new(1, "Bosch", "GSB 18V-55",
            "Do skręcania mebli, wiercenia w drewnie i metalu oraz wiercenia z udarem w murze.",
            "Najważniejsze parametry", "",
            "Bosch GSB 18V-55", "https://www.bosch-professional.com/pl/pl/products/gsb-18v-55-06019H5302920",
            [("Napięcie", "18 V"), ("Moment obrotowy", "55 Nm"), ("Uchwyt wiertarski", "do 13 mm")]),
        new(2, "Bosch", "GEX 125-1 AE",
            "Do wygładzania drewna przed lakierowaniem. Regulacja obrotów ułatwia pracę z różnymi materiałami.",
            "Najważniejsze parametry", "",
            "Bosch GEX 125-1 AE", "https://www.bosch-professional.com/pl/pl/products/gex-125-1-ae-0601387500",
            [("Talerz na rzep", "Ø 125 mm"), ("Moc", "250 W"), ("Masa", "1,3 kg")]),
        new(3, "Stihl", "MS 251",
            "Do cięcia drewna opałowego i prac w ogrodzie. Przed wynajmem sprawdź długość zamontowanej prowadnicy.",
            "Najważniejsze parametry", "Masa bez prowadnicy, łańcucha i paliwa.",
            "STIHL MS 251", "https://www.stihl.co.uk/en/p/chainsaws-ms-251-petrol-chainsaw-1863",
            [("Moc", "2,2 kW"), ("Pojemność silnika", "45,6 cm³"), ("Masa bez osprzętu i paliwa", "4,8 kg")]),
        new(4, "Altrad", "Plus 8 m",
            "Do prac przy elewacji. Pomost zapewnia miejsce na narzędzia i pozwala pracować wzdłuż ściany.",
            "Dla porównania · podobny sprzęt", "Wysokość pomostu dotyczy MP 806 z serii MP 800. Dla zestawu Plus 8 m potwierdź wysokość i dopuszczalne obciążenie.",
            "Altrad Mostostal MP 806", "https://altrad-mostostal.pl/wp-content/uploads/2022/05/instrukcje_przejezdne_PL_new.pdf#page=17",
            [("Poziom pomostu", "6,2 m"), ("Konstrukcja", "przejezdna"), ("Seria", "MP 800")]),
        new(5, "Krause", "Krause Corda 3x9",
            "Można ją rozstawić jako drabinę wolnostojącą albo oprzeć i wysunąć. Po złożeniu ma około 2,55 m długości.",
            "Najważniejsze parametry", "",
            "KRAUSE CORDA 3×9", "https://www.krause-systems.pl/krauseproducts/detail/product/10506-drabina-wielofunkcyjna-3x9-szczebli.html",
            [("Szczeble", "3 × 9"), ("Maks. obciążenie", "150 kg"), ("Masa", "ok. 13,5 kg")]),
        new(6, "Kärcher", "K 5 Premium",
            "Do mycia kostki, tarasu i narzędzi ogrodowych. Wąż o długości 10 m ułatwia pracę wokół auta.",
            "Najważniejsze parametry", "Długość węża dotyczy zestawu 1.324-800.0.",
            "Kärcher K 5 Premium, 1.324-800.0", "https://www.kaercher.com/rs/home-garden/peraci-pod-pritiskom/k-5-premium-13248000.html",
            [("Maks. ciśnienie", "145 bar"), ("Przepływ wody", "do 500 l/h"), ("Moc", "2,1 kW")]),
        new(7, "Kärcher", "NT 30/1",
            "Do zbierania wody, kurzu i grubszych zabrudzeń w warsztacie. Przy pyle budowlanym potwierdź klasę filtra.",
            "Przykładowy wariant", "Moc i filtr zależą od wersji. Przed wynajmem sprawdź pełne oznaczenie odkurzacza.",
            "Kärcher NT 30/1 Me Classic Edition", "https://www.kaercher.com/pl/professional/profesjonalne-odkurzacze-do-pracy-na-mokro-i-sucho/odkurzacze-classic/nt-30-1-me-classic-edition-14285680.html",
            [("Zbiornik", "30 l"), ("Tryb pracy", "mokro i sucho"), ("Moc turbiny", "1 500 W")]),
        new(8, "Honda", "EU22i",
            "Do zasilania narzędzi w terenie. Dobierając agregat, uwzględnij też pobór prądu przy rozruchu.",
            "Najważniejsze parametry", "",
            "Honda EU22i", "https://www.honda.co.uk/content/dam/local/uk/brochures/industrial/EU22i%20Launch%20Leaflet.pdf#page=1",
            [("Moc znamionowa", "1,8 kW"), ("Moc maksymalna", "2,2 kW"), ("Napięcie", "230 V")]),
        new(9, "Atika", "BWE 160",
            "Do mieszania betonu i zaprawy na budowie. Pojemność bębna nie określa ilości gotowej mieszanki z jednego cyklu.",
            "Dla porównania · podobny sprzęt", "Dane dotyczą porównywalnej betoniarki Dynamic 165. Dla BWE 160 potwierdź pojemność i wymagane zasilanie.",
            "ATIKA Dynamic 165 (230 V)", "https://www.lescha-atika.de/produkte/atika/betonmischer/atika-dynamic-165-230v/",
            [("Pojemność", "ok. 165 l"), ("Moc pobierana", "800 W"), ("Zasilanie", "230 V")]),
        new(10, "Wacker Neuson", "BPU 2540",
            "Do zagęszczania podłoża pod podjazdy i chodniki. Bieg wsteczny ułatwia pracę w wąskich miejscach.",
            "Potwierdź wersję", "Katalog podaje 144 kg dla BPU 2540. Przed doborem transportu potwierdź masę egzemplarza.",
            "Wacker Neuson BPU 2540 · katalog archiwalny", "https://cdn2.f-cdn.com/files/download/51955732/BROCHURES_2.pdf#page=20",
            [("Siła odśrodkowa", "25 kN"), ("Szerokość płyty", "40 cm"), ("Masa robocza", "144 kg")]),
        new(11, "Master", "Master B 35",
            "Do czasowego dogrzewania. Karta B 35 opisuje wersję olejową. Potwierdź rodzaj paliwa i wymagania wentylacyjne.",
            "Potwierdź wersję", "Dokumentacja B 35 opisuje nagrzewnicę olejową. Oznaczenie egzemplarza wymaga sprawdzenia.",
            "Master B 35 · katalog Dantherm", "https://www.master-ohrievace.sk/media/subory/2024/dg-portable-climate-solutions-catalogue-en.pdf#page=6",
            [("Moc grzewcza", "10 kW"), ("Przepływ powietrza", "280 m³/h"), ("Zużycie paliwa", "0,9 l/h")]),
        new(12, "Trotec", "DH 32",
            "Pomaga usuwać wilgoć po remoncie. Ilość zebranej wody zależy od temperatury i wilgotności pomieszczenia.",
            "Dla porównania · podobny sprzęt", "Dane dotyczą TTK 125 S o zbliżonej wydajności. Dla DH 32 potwierdź wielkość zbiornika i wydajność.",
            "Trotec TTK 125 S", "https://en.trotec.com/shop/ttk-125-s-dehumidifier.html",
            [("Maks. osuszanie", "32 l/24 h"), ("Zbiornik", "6 l"), ("Pomieszczenie", "do 60 m²")]),
        new(13, "Airpress", "Airpress 50",
            "Do pompowania i przedmuchiwania. Przy narzędziach pneumatycznych sprawdź, ile powietrza potrzebują na minutę.",
            "Przykładowy wariant", "Airpress oferuje kilka sprężarek 50 l. Ciśnienie i wydajność dotyczą wyłącznie wariantu HL 425-50.",
            "Airpress HL 425-50", "https://airpress.net/compressor-hl-425-50-8-bar-3-hp-2-2-kw-260-l-min-50-l-36843",
            [("Zbiornik", "50 l"), ("Maks. ciśnienie", "8 bar"), ("Wydajność", "260 l/min")]),
        new(14, "Kemppi", "Mastermig 222",
            "Do łączenia metalowych elementów w warsztacie. Przy wyborze spawarki sprawdź zasilanie i prąd dostępny podczas dłuższej pracy.",
            "Dla porównania · podobny sprzęt", "Parametry dotyczą MinarcMig 220 AUTO. Przed doborem materiałów potwierdź model i obsługiwany drut.",
            "Kemppi MinarcMig 220 AUTO", "https://resources.userdoc.kemppi.com/manuals/minarcmig-auto-om-de.pdf#page=27",
            [("Zasilanie", "230 V"), ("Zakres prądu", "20–220 A"), ("Praca ciągła przy 40°C", "120 A")]),
        new(15, "MTD", "MTD T/205",
            "Do spulchniania ziemi pod grządki i trawnik. Obrotowe noże rozbijają zbite bryły gleby.",
            "Potwierdź wersję", "Karta MTD podaje 40 cm. Przed pracą między grządkami potwierdź rozstaw noży w wypożyczanym zestawie.",
            "MTD T/205 · karta francuska", "https://www.mtdfrance.fr/sites/default/files/upload/product/fiches/T%20205.pdf#page=1",
            [("Szerokość robocza", "40 cm"), ("Moc znamionowa", "2 kW"), ("Masa", "ok. 34 kg")]),
        new(16, "Stihl", "HSA 56",
            "Do formowania krzewów i przycinania żywopłotów. Akumulator pozwala pracować wzdłuż ogrodzenia bez przedłużacza.",
            "Najważniejsze parametry", "",
            "STIHL HSA 56", "https://www.stihl.co.uk/content/dam/stihl/vu/gb/en/download-files/pdf-files/STIHL_GB_Product_Catalogue_2023.pdf#page=67",
            [("Długość cięcia", "45 cm"), ("Bez akumulatora", "2,9 kg"), ("Napięcie", "36 V")]),
        new(17, "Stihl", "BGA 57",
            "Do zbierania liści w jednym miejscu i oczyszczania ścieżek. Współpracuje z akumulatorami STIHL AK.",
            "Najważniejsze parametry", "",
            "STIHL BGA 57 · katalog 2024", "https://www.stihl.pl/content/dam/stihl/vu/pl/pl/download-files/pdf-files/STIHL_Katalog_2024_PL_db.pdf#page=167",
            [("Siła nadmuchu", "9 N"), ("Napięcie", "36 V"), ("Dysza okrągła", "do 55 m/s")]),
        new(18, "Neptun", "Neptun 2,6 m",
            "Do przewozu mebli i materiałów. Ładowność określa masę przewożonego towaru, a DMC obejmuje też samą przyczepę.",
            "Przykładowy wariant", "Wartości dla GN159 z DMC 750 kg. Przed załadunkiem potwierdź wersję i dane w dowodzie rejestracyjnym.",
            "Neptun N7-263 pro (GN159)", "https://neptun-anhaenger.com/przyczepy/n7-263-pro/",
            [("Podłoga skrzyni", "263 × 129 cm"), ("DMC", "750 kg"), ("Ładowność", "538 kg")]),
        new(19, "Bosch", "GLL 3-80",
            "Wyznacza jednocześnie poziom i dwa piony. Przydaje się podczas układania płytek, montażu szafek i stawiania ścianek.",
            "Najważniejsze parametry", "",
            "Bosch GLL 3-80", "https://www.bosch-professional.com/pl/pl/products/gll-3-80-0601063S00",
            [("Linie lasera", "3 × 360°"), ("Zasięg bez odbiornika", "30 m"), ("Dokładność", "±0,3 mm/m")]),
    ];
}
