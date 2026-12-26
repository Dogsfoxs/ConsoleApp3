using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ConsoleApp2;

class Program
{
    class Debtor
    {
        public Debtor(string fullname, DateTime birthDay, string phone, string email, string address, int debt)
        {
            this.FullName = fullname;
            this.BirthDay = birthDay;
            this.Phone = phone;
            this.Email = email;
            this.Address = address;
            this.Debt = debt;
        }

        public string FullName { get; set; }
        public DateTime BirthDay { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int Debt { get; set; }

        public override string ToString()
        {
            return $"{this.FullName} {this.BirthDay.ToShortDateString()} {this.Phone} {this.Email} {this.Address} {this.Debt}";
        }
    }

    static DateTime ParseDate(string date) => DateTime.Parse(date, CultureInfo.InvariantCulture);

    static int GetAge(DateTime birthDay)
    {
        var today = DateTime.Today;
        int age = today.Year - birthDay.Year;
        if (birthDay.Date > today.AddYears(-age)) age--;
        return age;
    }

    static string GetSurname(string fullName) =>
        fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Last();

    static int MonthsUntilNextBirthday(DateTime birthDay)
    {
        var today = DateTime.Today;
        int day = Math.Min(birthDay.Day, DateTime.DaysInMonth(today.Year, birthDay.Month));
        var nextBirthday = new DateTime(today.Year, birthDay.Month, day);

        if (nextBirthday < today)
        {
            int nextYear = today.Year + 1;
            day = Math.Min(birthDay.Day, DateTime.DaysInMonth(nextYear, birthDay.Month));
            nextBirthday = new DateTime(nextYear, birthDay.Month, day);
        }

        int months = (nextBirthday.Year - today.Year) * 12 + (nextBirthday.Month - today.Month);
        if (nextBirthday.Day < today.Day) months--;
        return Math.Max(0, months);
    }

    static List<Debtor> debtors = new List<Debtor>
    {
        new Debtor("Shirley T. Qualls", ParseDate("March 30, 1932"), "530-662-7732", "ShirleyTQualls@teleworm.us", "3565 Eagles Nest Drive Woodland, CA 95695", 2414),
        new Debtor("Danielle W. Grier", ParseDate("October 18, 1953"), "321-473-4178", "DanielleWGrier@rhyta.com", "1973 Stoneybrook Road Maitland, FL 32751", 3599),
        new Debtor("Connie W. Lemire", ParseDate("June 18, 1963"), "828-321-3751", "ConnieWLemire@rhyta.com", "2432 Hannah Street Andrews, NC 28901", 1219),
        new Debtor("Coy K. Adams", ParseDate("March 1, 1976"), "410-347-1307", "CoyKAdams@dayrep.com", "2411 Blue Spruce Lane Baltimore, MD 21202", 3784),
        new Debtor("Bernice J. Miles", ParseDate("June 1, 1988"), "912-307-6797", "BerniceJMiles@armyspy.com", "4971 Austin Avenue Savannah, GA 31401", 4060),
        new Debtor("Bob L. Zambrano", ParseDate("February 28, 1990"), "706-446-1649", "BobLZambrano@armyspy.com", "2031 Limer Street Augusta, GA 30901", 6628),
        new Debtor("Adam D. Bartlett", ParseDate("May 6, 1950"), "650-693-1758", "AdamDBartlett@rhyta.com", "2737 Rardin Drive San Jose, CA 95110", 5412),
        new Debtor("Pablo M. Skinner", ParseDate("August 26, 1936"), "630-391-2034", "PabloMSkinner@armyspy.com", "16 Fraggle Drive Hickory Hills, IL 60457", 11097),
        new Debtor("Dorothy J. Brown", ParseDate("July 9, 1971"), "270-456-3288", "DorothyJBrown@rhyta.com", "699 Harper Street Louisville, KY 40202", 7956),
        new Debtor("Larry A. Miracle", ParseDate("May 22, 1998"), "301-621-3318", "LarryAMiracle@jourrapide.com", "2940 Adams Avenue Columbia, MD 21044", 7150),
        new Debtor("Donna B. Maynard", ParseDate("January 26, 1944"), "520-297-0575", "DonnaBMaynard@teleworm.us", "4821 Elk Rd Little Tucson, AZ 85704", 2910),
        new Debtor("Jessica J. Stoops", ParseDate("April 22, 1989"), "360-366-8101", "JessicaJStoops@dayrep.com", "2527 Terra Street Custer, WA 98240", 11805),
        new Debtor("Audry M. Styles", ParseDate("February 7, 1937"), "978-773-4802", "AudryMStyles@jourrapide.com", "151 Christie Way Marlboro, MA 01752", 1001),
        new Debtor("Violet R. Anguiano", ParseDate("November 4, 1958"), "585-340-7888", "VioletRAnguiano@dayrep.com", "1460 Walt Nuzum Farm Road Rochester, NY 14620", 9128),
        new Debtor("Charles P. Segundo", ParseDate("October 21, 1970"), "415-367-3341", "CharlesPSegundo@dayrep.com", "1824 Roosevelt Street Fremont, CA 94539", 5648),
        new Debtor("Paul H. Sturtz", ParseDate("September 15, 1944"), "336-376-1732", "PaulHSturtz@dayrep.com", "759 Havanna Street Saxapahaw, NC 27340", 10437),
        new Debtor("Doris B. King", ParseDate("October 10, 1978"), "205-231-8973", "DorisBKing@rhyta.com", "3172 Bedford Street Birmingham, AL 35203", 7230),
        new Debtor("Deanna J. Donofrio", ParseDate("April 16, 1983"), "952-842-7576", "DeannaJDonofrio@rhyta.com", "1972 Orchard Street Bloomington, MN 55437", 515),
        new Debtor("Martin S. Malinowski", ParseDate("January 17, 1992"), "765-599-3523", "MartinSMalinowski@dayrep.com", "3749 Capitol Avenue New Castle, IN 47362", 1816),
        new Debtor("Melissa R. Arner", ParseDate("May 24, 1974"), "530-508-7328", "MelissaRArner@armyspy.com", "922 Hill Croft Farm Road Sacramento, CA 95814", 5037),
        new Debtor("Kelly G. Hoffman", ParseDate("September 22, 1969"), "505-876-8935", "KellyGHoffman@armyspy.com", "4738 Chapmans Lane Grants, NM 87020", 7755),
        new Debtor("Doyle B. Short", ParseDate("June 15, 1986"), "989-221-4363", "DoyleBShort@teleworm.us", "124 Wood Street Saginaw, MI 48607", 11657),
        new Debtor("Lorrie R. Gilmore", ParseDate("December 23, 1960"), "724-306-7138", "LorrieRGilmore@teleworm.us", "74 Pine Street Pittsburgh, PA 15222", 9693),
        new Debtor("Lionel A. Cook", ParseDate("April 16, 1972"), "201-627-5962", "LionelACook@jourrapide.com", "29 Goldleaf Lane Red Bank, NJ 07701", 2712),
        new Debtor("Charlene C. Burke", ParseDate("January 18, 1990"), "484-334-9729", "CharleneCBurke@armyspy.com", "4686 Renwick Drive Philadelphia, PA 19108", 4016),
        new Debtor("Tommy M. Patton", ParseDate("June 30, 1981"), "774-571-6481", "TommyMPatton@rhyta.com", "748 Rockford Road Westborough, MA 01581", 349),
        new Debtor("Kristin S. Bloomer", ParseDate("June 16, 1944"), "443-652-0734", "KristinSBloomer@dayrep.com", "15 Hewes Avenue Towson, MD 21204", 9824),
        new Debtor("Daniel K. James", ParseDate("November 10, 1997"), "801-407-4693", "DanielKJames@rhyta.com", "3052 Walton Street Salt Lake City, UT 84104", 8215),
        new Debtor("Paula D. Henry", ParseDate("September 6, 1976"), "618-378-5307", "PaulaDHenry@rhyta.com", "3575 Eagle Street Norris City, IL 62869", 5766),
        new Debtor("Donna C. Sandoval", ParseDate("December 13, 1947"), "540-482-5463", "DonnaCSandoval@rhyta.com", "675 Jehovah Drive Martinsville, VA 24112", 8363),
        new Debtor("Robert T. Taylor", ParseDate("August 17, 1932"), "270-596-6442", "RobertTTaylor@armyspy.com", "2812 Rowes Lane Paducah, KY 42001", 7785),
        new Debtor("Donna W. Alamo", ParseDate("December 9, 1948"), "978-778-2533", "DonnaWAlamo@teleworm.us", "4367 Christie Way Marlboro, MA 01752", 10030),
        new Debtor("Amy R. Parmer", ParseDate("May 19, 1995"), "480-883-4934", "AmyRParmer@armyspy.com", "85 Elmwood Avenue Chandler, AZ 85249", 5347),
        new Debtor("Newton K. Evans", ParseDate("October 8, 1986"), "303-207-9084", "NewtonKEvans@rhyta.com", "3552 Columbia Road Greenwood Village, CO 80111", 9838),
        new Debtor("Kathleen C. Chaney", ParseDate("January 5, 1949"), "605-245-3513", "KathleenCChaney@rhyta.com", "316 Elsie Drive Fort Thompson, SD 57339", 1672),
        new Debtor("Manuel C. Johnson", ParseDate("February 23, 1957"), "606-247-2659", "ManuelCJohnson@jourrapide.com", "4146 May Street Sharpsburg, KY 40374", 9195),
        new Debtor("Carla A. Creagh", ParseDate("November 21, 1988"), "614-307-8974", "CarlaACreagh@dayrep.com", "3106 Bates Brothers Road Columbus, OH 43215", 11271),
        new Debtor("Norma M. New", ParseDate("May 18, 1988"), "857-492-8703", "NormaMNew@jourrapide.com", "965 Metz Lane Woburn, MA 01801", 9761),
        new Debtor("Roy D. Green", ParseDate("January 27, 1983"), "308-340-5981", "RoyDGreen@jourrapide.com", "401 Romrog Way Grand Island, NE 68801", 10771),
        new Debtor("Cristy J. Jensen", ParseDate("November 2, 1935"), "440-626-9550", "CristyJJensen@jourrapide.com", "2177 Harley Vincent Drive Cleveland, OH 44113", 5205),
        new Debtor("Nancy J. Fergerson", ParseDate("June 10, 1993"), "219-987-8498", "NancyJFergerson@dayrep.com", "3584 Jadewood Drive Demotte, IN 46310", 1276),
        new Debtor("Dave N. Rodriguez", ParseDate("January 21, 1938"), "214-540-2499", "DaveNRodriguez@rhyta.com", "1890 Poco Mas Drive Dallas, TX 75247", 9132),
        new Debtor("James E. Denning", ParseDate("May 4, 1988"), "504-289-8640", "JamesEDenning@jourrapide.com", "1444 Rose Avenue Metairie, LA 70001", 8176),
        new Debtor("Richard M. Thomas", ParseDate("February 13, 1972"), "510-735-3359", "RichardMThomas@jourrapide.com", "4454 Green Avenue Oakland, CA 94609", 7875),
        new Debtor("Lakisha R. Forrest", ParseDate("December 1, 1973"), "334-830-1181", "LakishaRForrest@armyspy.com", "3121 Quarry Drive Montgomery, AL 36117", 3088),
        new Debtor("Pamela H. Beauchamp", ParseDate("November 20, 1959"), "801-559-6347", "PamelaHBeauchamp@jourrapide.com", "3239 Tori Lane Salt Lake City, UT 84104", 6588)
    };

    static void Main()
    {
        // 1) rhyta.com ve ya dayrep.com domenlerinde emaili olan borclular
        Console.WriteLine("1) Email domeni rhyta.com ve ya dayrep.com olan borclular:");
        var q1 = debtors.Where(d =>
            d.Email.EndsWith("@rhyta.com", StringComparison.OrdinalIgnoreCase) ||
            d.Email.EndsWith("@dayrep.com", StringComparison.OrdinalIgnoreCase));
        foreach (var d in q1) Console.WriteLine(d);

        // 2) Yashi 26-dan 36-ya qeder olan borclular
        Console.WriteLine("\n2) Yashi 26-dan 36-ya qeder olan borclular:");
        var q2 = debtors.Where(d =>
        {
            int age = GetAge(d.BirthDay);
            return age >= 26 && age <= 36;
        });
        foreach (var d in q2) Console.WriteLine($"{d.FullName} (Yas: {GetAge(d.BirthDay)})");

        // 3) Borcu 5000-den cox olmayan borclular
        Console.WriteLine("\n3) Borcu 5000-den cox olmayan borclular:");
        var q3 = debtors.Where(d => d.Debt <= 5000);
        foreach (var d in q3) Console.WriteLine(d);

        // 4) Butov adi 18 simvoldan cox olan ve telefon nomresinde en azi 2 eded 7 reqemi olan borclular
        Console.WriteLine("\n4) Adi 18 simvoldan cox ve telefonunda en azi 2 eded '7' olan borclular:");
        var q4 = debtors.Where(d => d.FullName.Length > 18 && d.Phone.Count(c => c == '7') >= 2);
        foreach (var d in q4) Console.WriteLine(d);

        // 5) Qishda anadan olan borclular (dekabr, yanvar, fevral)
        Console.WriteLine("\n5) Qishda anadan olan borclular:");
        var q5 = debtors.Where(d => d.BirthDay.Month == 12 || d.BirthDay.Month == 1 || d.BirthDay.Month == 2);
        foreach (var d in q5) Console.WriteLine(d);

        // 6) Borcu orta borcdan cox olanlar (evvel soyada gore, sonra borcun azalmasina gore)
        double avgDebt = debtors.Average(d => d.Debt);
        Console.WriteLine($"\n6) Borcu orta borcdan ({avgDebt:F2}) cox olan borclular:");
        var q6 = debtors
            .Where(d => d.Debt > avgDebt)
            .OrderBy(d => GetSurname(d.FullName))
            .ThenByDescending(d => d.Debt);
        foreach (var d in q6) Console.WriteLine(d);

        // 7) Telefon nomresinde 8 olmayan borclularin soyadi, yashi ve borcu
        Console.WriteLine("\n7) Telefonunda '8' olmayan borclular (soyad, yas, borc):");
        var q7 = debtors
            .Where(d => !d.Phone.Contains('8'))
            .Select(d => new { Surname = GetSurname(d.FullName), Age = GetAge(d.BirthDay), d.Debt });
        foreach (var item in q7) Console.WriteLine($"{item.Surname} | Yas: {item.Age} | Borc: {item.Debt}");

        // 8) Adinda ve soyadinda en azi 3 eyni herf olanlar (elifba sirasi ile)
        Console.WriteLine("\n8) Adinda ve soyadinda en azi 3 eyni herf olan borclular:");
        var q8 = debtors
            .Where(d => d.FullName
                .Where(char.IsLetter)
                .Select(char.ToLowerInvariant)
                .GroupBy(c => c)
                .Any(g => g.Count() >= 3))
            .OrderBy(d => d.FullName);
        foreach (var d in q8) Console.WriteLine(d.FullName);

        // 9) En cox borclunun doguldugu il
        var mostCommonYear = debtors
            .GroupBy(d => d.BirthDay.Year)
            .OrderByDescending(g => g.Count())
            .First();
        Console.WriteLine($"\n9) En cox borclunun doguldugu il: {mostCommonYear.Key} ({mostCommonYear.Count()} nefer)");

        // 10) Borcu en boyuk olan 5 borclu
        Console.WriteLine("\n10) Borcu en boyuk olan 5 borclu:");
        var q10 = debtors.OrderByDescending(d => d.Debt).Take(5);
        foreach (var d in q10) Console.WriteLine($"{d.FullName} - {d.Debt}");

        // 11) Umumi borcun cemi
        int totalDebt = debtors.Sum(d => d.Debt);
        Console.WriteLine($"\n11) Umumi borc: {totalDebt}");

        // 12) 2-ci dunya muharibesini gormush borclular (2 sentyabr 1945-e qeder dogulanlar)
        Console.WriteLine("\n12) 2-ci dunya muharibesini gormush borclular:");
        var q12 = debtors.Where(d => d.BirthDay <= new DateTime(1945, 9, 2));
        foreach (var d in q12) Console.WriteLine($"{d.FullName} ({d.BirthDay.ToShortDateString()})");

        // 13) Telefon nomresinde tekrar reqem olmayan borclular ve borclari
        Console.WriteLine("\n13) Nomresinde tekrar reqem olmayan borclular:");
        var q13 = debtors
            .Where(d =>
            {
                var digits = d.Phone.Where(char.IsDigit).ToList();
                return digits.Distinct().Count() == digits.Count;
            })
            .Select(d => new { d.FullName, d.Phone, d.Debt });
        foreach (var item in q13) Console.WriteLine($"{item.FullName} | {item.Phone} | Borc: {item.Debt}");

        // 14 ) Her ay 500 AZN odemekle novbeti ad gunune qeder borcunu baglaya bilenler
        Console.WriteLine("\n14) Ayda 500 AZN odemekle novbeti ad gunune kimi borcunu qurtara bilenler:");
        var q14 = debtors.Where(d => MonthsUntilNextBirthday(d.BirthDay) * 500 >= d.Debt);
        foreach (var d in q14)
            Console.WriteLine($"{d.FullName} | Borc: {d.Debt} | Qalan ay: {MonthsUntilNextBirthday(d.BirthDay)}");

        // 15) Herflerinden "smile" sozunu duzeltmek mumkun olan borclular
        Console.WriteLine("\n15) Herflerinden \"smile\" sozunu yazmaq mumkun olan borclular:");
        const string word = "smile";
        var q15 = debtors.Where(d => word.All(ch => d.FullName.Contains(ch, StringComparison.OrdinalIgnoreCase)));
        foreach (var d in q15) Console.WriteLine(d.FullName);
    }
}
