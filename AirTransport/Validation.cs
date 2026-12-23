using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;

//בדיקת תעודת זהות 
public class validation
{
    public static bool LegalId(string s)
    {
        int x;
        if (!int.TryParse(s, out x))
            return false;
        if (s.Length < 5 || s.Length > 9)
            return false;
        for (int i = s.Length; i < 9; i++)
            s = "0" + s;
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            int k = ((i % 2) + 1) * (Convert.ToInt32(s[i]) - '0');
            if (k > 9)
                k -= 9;
            sum += k;

        }
        return sum % 10 == 0;
    }

    //אותיות בלבד

    public static bool IsHebrew(string word)
    {
        string pattern = @"\b[א-ת-\s ]+$";
        Regex reg = new Regex(pattern);
        return reg.IsMatch(word);

    }
    //טלפון
    public static bool IsTelephone(string tel)
    {
        string pattern = @"\b0[ 2 4 7 8 3 77][2-9]\d{6}$";
        Regex reg = new Regex(pattern);
        return reg.IsMatch(tel);

    }

    //פלאפון
    public static bool IsCellPhone(string tel)
    {
        string pattern = @"\b05[0 2 4 5 6 7 8 3][2-9]\d{6}$";
        Regex reg = new Regex(pattern);
        return reg.IsMatch(tel);
    }



    //חישוב גיל לפי תאריך לידה
    public static int GetAge(DateTime d)
    {
        DateTime t = DateTime.Today;
        int age = t.Year - d.Year;
        if (t < d.AddYears(age)) age--;
        return age;
    }

    //בדיקה שהטקסט בפורמט של 
    public static bool CheackMail(string t)
    {
        //דוא"ל
        if (t.Length == 0)
            return true;
        else //בדיקה שהטקסט מכיל את הסימנים '.' ו-'@'.
            if ((t.IndexOf("@") == -1) || (t.IndexOf(".") == -1))
            return false;
        else //אם הכתובת נכונה


            return true;

    }
    //   מספרים בלבד
    public static bool IsNumber(string num)
    {
        string pattern = @"\b[1-9-0\s]+$";
        Regex reg = new Regex(pattern);
        return reg.IsMatch(num);

    }
    //בדיקת אשראי
    public static bool CheckCredit(string cardNumber)
    {
        // השארת ספרות בלבד
        cardNumber = new string(cardNumber.Where(char.IsDigit).ToArray());

        if (string.IsNullOrEmpty(cardNumber))
            return false;

        int sum = 0;
        bool alternate = false;

        // מעבר מהספרה האחרונה להתחלה
        for (int i = cardNumber.Length - 1; i >= 0; i--)
        {
            int n = int.Parse(cardNumber[i].ToString());

            if (alternate)
            {
                n *= 2;

                if (n > 9)
                    n -= 9;
            }

            sum += n;
            alternate = !alternate;
        }

        return (sum % 10 == 0);
    }
    // IsValidAircraftModel - בודקת אם דגם המטוס עומד בתקן
    // מחזירה true אם תקין, false אם לא
    public static bool IsValidAircraftModel(string model)
    {
        // קלט ריק
        if (string.IsNullOrWhiteSpace(model))
            return false;

        model = model.Trim();

        // בדיקת אורך
        if (model.Length < 3 || model.Length > 12)
            return false;

        // תבניות תקניות
        string[] patterns =
        {
        @"^\d{3}-\d{1,3}[A-Za-z]{0,2}$",    // 737-800, 777-300ER
        @"^A\d{3}(-\d{3})?([A-Za-z]{3})?$", // A320, A330-300, A320neo
        @"^E\d{3}$"                         // E175, E190
    };

        foreach (string pattern in patterns)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(model, pattern,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                return true;
        }

        return false;
    }
    // מספר חברת תעופה - ספרות בלבד, עד 9 ספרות, וגדול מאפס
    public static bool IsValidAirlineId(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            return false;

        if (!Regex.IsMatch(s.Trim(), @"^[0-9]{1,9}$"))
            return false;

        return int.Parse(s.Trim()) > 0;
    }

    // שם (חברה או ארץ) - עברית או אנגלית, לפחות 2 תווים
    public static bool IsValidName(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            return false;

        s = s.Trim();

        if (s.Length < 2 || s.Length > 30)
            return false;

        // מתחיל באות, ואחריה אותיות, רווח, מקף, נקודה, גרש או גרשיים
        return Regex.IsMatch(s, @"^[A-Za-zא-ת][A-Za-zא-ת \-.'""]*$");
    }

    
   
}