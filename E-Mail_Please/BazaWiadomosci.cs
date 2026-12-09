
using System.Collections.Generic;

namespace E_Mail_Please
{
    public static class BazaWiadomosci
    {
        public static List<Wiadomosc> PobierzWiadomosci()
        {
            List<Wiadomosc> lista = new List<Wiadomosc>();

            Wiadomosc mail1 = new Wiadomosc();

            mail1.Temat = "Weryfikacja konta";
            mail1.Nadawca = "pomoc@konto-przyklad.example";
            mail1.Tresc = "Twoje konto zostanie zablokowane. " +
                          "Podaj hasło, aby je zweryfikować.";

            mail1.CzyPhishing = true;
            mail1.PoziomTrudnosci = 1;
            mail1.Wyjasnienie =
                "To wiadomość phishingowa. Nadawca próbuje wywołać " +
                "presję czasu, grożąc zablokowaniem konta. " +
                "Dodatkowo prosi o podanie hasła, " +
                "którego nie należy przesyłać w odpowiedzi na e-mail.";

            mail1.PrawidloweElementy.Add("Prośba o dane osobowe");
            mail1.PrawidloweElementy.Add("Presja czasu");


            lista.Add(mail1);

            Wiadomosc mail2 = new Wiadomosc();

            mail2.Temat = "Potwierdzenie zamówienia";
            mail2.Nadawca = "sklep@zakupy.example";
            mail2.Tresc = "Dzień dobry!\r\n\r\n" +
                          "Dziękujemy za złożenie zamówienia. " +
                          "Twoja przesyłka została przygotowana do wysyłki.\r\n\r\n" +
                          "Pozdrawiamy,\r\nZespół sklepu";
            mail2.CzyPhishing = false;
            mail2.PoziomTrudnosci = 1;
            mail2.Wyjasnienie =
                "W naszej grze jest to bezpieczna wiadomość. " +
                "Zawiera zwykłe potwierdzenie zamówienia i nie prosi " +
                "o podanie hasła ani danych płatniczych. " +
                "W prawdziwej poczcie warto jednak sprawdzić, " +
                "czy rzeczywiście składaliśmy takie zamówienie.";


            lista.Add(mail2);


            Wiadomosc mail3 = new Wiadomosc();

            mail3.Temat = "Aktualizacja danych płatniczych";
            mail3.Nadawca = "platnosci@centrum-konta.example";
            mail3.Tresc = "Szanowny Kliencie,\r\n\r\n" +
                          "Nie udało nam się potwierdzić danych " +
                          "płatniczych przypisanych do Twojego konta.\r\n\r\n" +
                          "Prosimy o ponowne wprowadzenie numeru karty " +
                          "oraz kodu zabezpieczającego, aby zachować " +
                          "dostęp do usługi.";

            mail3.CzyPhishing = true;
            mail3.PoziomTrudnosci = 2;
            mail3.Wyjasnienie =
                "To wiadomość phishingowa. Nadawca próbuje wyłudzić " +
                "numer karty płatniczej i kod zabezpieczający. " +
                "Takich danych nie należy podawać na podstawie " +
                "prośby otrzymanej w wiadomości e-mail.";

            mail3.PrawidloweElementy.Add("Prośba o dane osobowe");

            lista.Add(mail3);


            Wiadomosc mail4 = new Wiadomosc();

            mail4.Temat = "Przypomnienie o spotkaniu";
            mail4.Nadawca = "kalendarz@planer.example";
            mail4.Tresc = "Dzień dobry!\r\n\r\n" +
                          "Przypominamy o spotkaniu zaplanowanym " +
                          "na jutro na godzinę 11:00.\r\n\r\n" +
                          "Szczegóły możesz sprawdzić " +
                          "w swojej aplikacji kalendarza.\r\n\r\n" +
                          "Pozdrawiamy,\r\nZespół Planera";

            mail4.CzyPhishing = false;
            mail4.PoziomTrudnosci = 2;

            mail4.Wyjasnienie =
                "W naszej grze jest to bezpieczna wiadomość. " +
                "Nie zawiera prośby o hasło, dane osobowe " +
                "ani podejrzanego linku. " +
                "W rzeczywistej sytuacji warto jednak sprawdzić, " +
                "czy takie spotkanie rzeczywiście zaplanowano.";

            lista.Add(mail4);


            Wiadomosc mail5 = new Wiadomosc();

            mail5.Temat = "Nietypowe logowanie do konta";
            mail5.Nadawca = "pomoc@pocztapro-konto.example";
            mail5.Tresc = "Dzień dobry,\r\n\r\n" +
                          "Wykryliśmy nietypowe logowanie " +
                          "do Twojego konta PocztaPro.\r\n\r\n" +
                          "Aby uniknąć jego zablokowania, " +
                          "potwierdź swoje hasło w ciągu 30 minut.\r\n\r\n" +
                          "Link do weryfikacji:\r\n" +
                          "https://pocztapro-konto.example/sprawdz\r\n\r\n" +
                          "Zespół bezpieczeństwa PocztaPro";

            mail5.CzyPhishing = true;
            mail5.PoziomTrudnosci = 2;

            mail5.Wyjasnienie =
                "To wiadomość phishingowa. Nadawca podszywa się " +
                "pod fikcyjną usługę PocztaPro, której właściwa " +
                "domena w naszej symulacji to pocztapro.example. " +
                "Adres nadawcy i link prowadzą do innej domeny. " +
                "Wiadomość wywołuje presję czasu i próbuje " +
                "nakłonić użytkownika do podania hasła.";

            mail5.PrawidloweElementy.Add("Podejrzany nadawca");
            mail5.PrawidloweElementy.Add("Podejrzany link");
            mail5.PrawidloweElementy.Add("Prośba o dane osobowe");
            mail5.PrawidloweElementy.Add("Presja czasu");

            lista.Add(mail5);

            Wiadomosc mail6 = new Wiadomosc();

            mail6.Temat = "Potwierdzenie dostępu do platformy";
            mail6.Nadawca = "powiadomienia@uczelnia-konto.example";

            mail6.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "W ramach okresowej aktualizacji zabezpieczeń " +
                "prosimy o potwierdzenie dostępu do konta uczelnianego.\r\n\r\n" +
                "Aby zachować dostęp do platformy, " +
                "zaloguj się ponownie przed końcem dnia:\r\n" +
                "https://uczelnia-konto.example/potwierdz\r\n\r\n" +
                "Z poważaniem,\r\n" +
                "Dział wsparcia technicznego";

            mail6.CzyPhishing = true;
            mail6.PoziomTrudnosci = 3;

            mail6.Wyjasnienie =
                "To wiadomość phishingowa. W naszej symulacji " +
                "prawidłowa domena uczelni to uczelnia.example. " +
                "Nadawca używa podobnej, ale innej domeny: " +
                "uczelnia-konto.example. Link również prowadzi " +
                "do tej podejrzanej domeny. Wiadomość próbuje " +
                "nakłonić użytkownika do zalogowania się " +
                "pod presją czasu.";

            mail6.PrawidloweElementy.Add("Podejrzany nadawca");
            mail6.PrawidloweElementy.Add("Podejrzany link");
            mail6.PrawidloweElementy.Add("Presja czasu");

            lista.Add(mail6);

            Wiadomosc mail7 = new Wiadomosc();

            mail7.Temat = "Materiały po szkoleniu";
            mail7.Nadawca = "organizator@kursy.example";

            mail7.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Dziękujemy za udział w szkoleniu.\r\n\r\n" +
                "Materiały ze spotkania są już dostępne " +
                "w panelu uczestnika.\r\n\r\n" +
                "Możesz otworzyć aplikację kursową " +
                "i przejść do zakładki Materiały.\r\n\r\n" +
                "Pozdrawiamy,\r\nZespół organizacyjny";

            mail7.CzyPhishing = false;
            mail7.PoziomTrudnosci = 2;

            mail7.Wyjasnienie =
                "W naszej symulacji jest to bezpieczna wiadomość. " +
                "Nie zawiera podejrzanego linku ani prośby " +
                "o podanie hasła lub innych poufnych danych. " +
                "Zachęca do samodzielnego otwarcia aplikacji. " +
                "W rzeczywistości warto również upewnić się, " +
                "że uczestniczyliśmy w takim szkoleniu.";

            lista.Add(mail7);

            Wiadomosc mail8 = new Wiadomosc();

            mail8.Temat = "Powiadomienie o nowym logowaniu";
            mail8.Nadawca = "powiadomienia@bezpieczne-konto.example";

            mail8.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Odnotowaliśmy logowanie do Twojego konta " +
                "z nowego urządzenia.\r\n\r\n" +
                "Jeśli to Ty, nie musisz podejmować " +
                "żadnych działań.\r\n\r\n" +
                "Jeśli nie rozpoznajesz tej aktywności, " +
                "otwórz samodzielnie aplikację i sprawdź " +
                "historię logowań w ustawieniach bezpieczeństwa.\r\n\r\n" +
                "Zespół bezpieczeństwa";

            mail8.CzyPhishing = false;
            mail8.PoziomTrudnosci = 3;

            mail8.Wyjasnienie =
                "W naszej symulacji jest to prawdziwe " +
                "powiadomienie dotyczące bezpieczeństwa. " +
                "Wiadomość nie zawiera linku do logowania " +
                "ani nie żąda hasła. Zaleca samodzielne " +
                "otwarcie aplikacji. W prawdziwej sytuacji " +
                "należy także zweryfikować nadawcę.";

            lista.Add(mail8);

            Wiadomosc mail9 = new Wiadomosc();

            mail9.Temat = "Udostępniono Ci nowy dokument";
            mail9.Nadawca = "dokumenty@dyskfirmowy-udostepnienie.example";

            mail9.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Użytkownik działu administracji udostępnił " +
                "Ci dokument do zapoznania się.\r\n\r\n" +
                "Aby wyświetlić dokument, zaloguj się " +
                "przy użyciu firmowego loginu i hasła:\r\n" +
                "https://dyskfirmowy-logowanie.example/podglad\r\n\r\n" +
                "To automatyczne powiadomienie " +
                "z systemu DyskFirmowy.";

            mail9.CzyPhishing = true;
            mail9.PoziomTrudnosci = 3;

            mail9.Wyjasnienie =
                "To phishing. W naszej symulacji prawidłowa " +
                "domena usługi to dyskfirmowy.example. " +
                "Nadawca i link wykorzystują podobne, " +
                "ale inne domeny. Wiadomość zachęca " +
                "do wpisania firmowego loginu i hasła " +
                "na podejrzanej stronie.";

            mail9.PrawidloweElementy.Add("Podejrzany nadawca");
            mail9.PrawidloweElementy.Add("Podejrzany link");
            mail9.PrawidloweElementy.Add("Prośba o dane osobowe");

            lista.Add(mail9);

            Wiadomosc mail10 = new Wiadomosc();

            mail10.Temat = "Zmiana ustawień bezpieczeństwa";
            mail10.Nadawca = "bezpieczenstwo@pocztapro.example";

            mail10.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Informujemy, że ustawienia bezpieczeństwa " +
                "Twojego konta PocztaPro zostały zmienione.\r\n\r\n" +
                "Jeśli zmiana została wykonana przez Ciebie, " +
                "nie musisz podejmować żadnych działań.\r\n\r\n" +
                "Jeżeli nie rozpoznajesz tej operacji, " +
                "otwórz samodzielnie aplikację PocztaPro " +
                "i sprawdź ustawienia konta.\r\n\r\n" +
                "Zespół PocztaPro";

            mail10.CzyPhishing = false;
            mail10.PoziomTrudnosci = 3;

            mail10.Wyjasnienie =
                "W naszej symulacji jest to bezpieczna wiadomość. " +
                "Nadawca korzysta z prawidłowej domeny " +
                "pocztapro.example. Wiadomość nie zawiera " +
                "podejrzanego linku ani prośby o hasło. " +
                "Zachęca do samodzielnego otwarcia aplikacji. " +
                "W rzeczywistości sam adres nadawcy nie jest " +
                "jednak wystarczającym dowodem autentyczności.";

            lista.Add(mail10);

            Wiadomosc mail11 = new Wiadomosc();

            mail11.Temat = "Potwierdzenie danych do faktury";
            mail11.Nadawca = "rozliczenia@fakturo-rozliczenia.example";

            mail11.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "W systemie Fakturo wykryto rozbieżność " +
                "w danych rozliczeniowych Twojego konta.\r\n\r\n" +
                "Prosimy o sprawdzenie danych firmy " +
                "oraz ponowne zalogowanie się do panelu:\r\n" +
                "https://fakturo-rozliczenia.example/potwierdz\r\n\r\n" +
                "Z poważaniem,\r\n" +
                "Dział rozliczeń Fakturo";

            mail11.CzyPhishing = true;
            mail11.PoziomTrudnosci = 3;

            mail11.Wyjasnienie =
                "To wiadomość phishingowa. W naszej symulacji " +
                "prawidłowa domena usługi to fakturo.example. " +
                "Nadawca wykorzystuje podobną domenę " +
                "fakturo-rozliczenia.example. Link prowadzi " +
                "do tej samej podejrzanej domeny. " +
                "Wiadomość próbuje nakłonić użytkownika " +
                "do podania danych logowania na fałszywej stronie.";

            mail11.PrawidloweElementy.Add("Podejrzany nadawca");
            mail11.PrawidloweElementy.Add("Podejrzany link");
            mail11.PrawidloweElementy.Add("Prośba o dane osobowe");

            lista.Add(mail11);

            Wiadomosc mail12 = new Wiadomosc();

            mail12.Temat = "Dokument księgowy do zatwierdzenia";
            mail12.Nadawca = "dokumenty@biuro-faktury.example";

            mail12.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "W załączeniu przesyłamy dokument księgowy " +
                "wymagający pilnego zatwierdzenia.\r\n\r\n" +
                "Nazwa załącznika:\r\n" +
                "Faktura_grudzien.pdf.exe\r\n\r\n" +
                "Prosimy o otwarcie dokumentu " +
                "i przesłanie potwierdzenia w ciągu 2 godzin.\r\n\r\n" +
                "Dział księgowości";

            mail12.CzyPhishing = true;
            mail12.PoziomTrudnosci = 3;

            mail12.Wyjasnienie =
                "To niebezpieczna wiadomość. Nazwa pliku " +
                "Faktura_grudzien.pdf.exe sugeruje dokument PDF, " +
                "ale końcówka .exe oznacza plik wykonywalny. " +
                "Wiadomość dodatkowo wywołuje presję czasu, " +
                "żądając pilnego zatwierdzenia dokumentu. " +
                "Nie należy uruchamiać podejrzanych załączników.";

            mail12.PrawidloweElementy.Add("Podejrzany załącznik");
            mail12.PrawidloweElementy.Add("Presja czasu");

            lista.Add(mail12);

            Wiadomosc mail13 = new Wiadomosc();

            mail13.Temat = "Potwierdzenie ustawień konta";
            mail13.Nadawca = "bezpieczenstwo@pocztapro.example";

            mail13.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Wprowadziliśmy zmiany w sposobie " +
                "zarządzania bezpieczeństwem kont PocztaPro.\r\n\r\n" +
                "Aby potwierdzić swoje ustawienia, " +
                "otwórz poniższą stronę i zaloguj się " +
                "przy użyciu obecnego hasła:\r\n\r\n" +
                "https://pocztapro-panel.example/ustawienia\r\n\r\n" +
                "Z poważaniem,\r\n" +
                "Zespół PocztaPro";

            mail13.CzyPhishing = true;
            mail13.PoziomTrudnosci = 3;

            mail13.Wyjasnienie =
                "To phishing. Adres nadawcy wygląda prawidłowo, " +
                "ale sam widoczny adres e-mail nie gwarantuje " +
                "autentyczności wiadomości. W naszej symulacji " +
                "oficjalna domena usługi to pocztapro.example, " +
                "natomiast link prowadzi do pocztapro-panel.example. " +
                "Wiadomość próbuje nakłonić użytkownika " +
                "do wpisania hasła na fałszywej stronie.";

            mail13.PrawidloweElementy.Add("Podejrzany link");
            mail13.PrawidloweElementy.Add("Prośba o dane osobowe");

            lista.Add(mail13);

            Wiadomosc mail14 = new Wiadomosc();

            mail14.Temat = "Aktualizacja harmonogramu zajęć";
            mail14.Nadawca = "dziekanat@uczelnia.example";

            mail14.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Informujemy, że opublikowano " +
                "zaktualizowany harmonogram zajęć " +
                "na nadchodzący tydzień.\r\n\r\n" +
                "Nowy plan jest dostępny " +
                "w oficjalnym portalu uczelni:\r\n" +
                "https://uczelnia.example/plan\r\n\r\n" +
                "Wiadomość ma charakter informacyjny " +
                "i nie wymaga przesyłania żadnych danych.\r\n\r\n" +
                "Dziekanat";

            mail14.CzyPhishing = false;
            mail14.PoziomTrudnosci = 3;

            mail14.Wyjasnienie =
                "W naszej symulacji jest to bezpieczna wiadomość. " +
                "Nadawca i link korzystają z oficjalnej domeny " +
                "uczelnia.example. Wiadomość nie prosi o hasło " +
                "ani dane osobowe. Samo występowanie linku " +
                "nie oznacza phishingu. W rzeczywistości należy " +
                "jednak sprawdzać prawdziwy adres docelowy " +
                "i nie polegać wyłącznie na nazwie nadawcy.";

            lista.Add(mail14);

            Wiadomosc mail15 = new Wiadomosc();

            mail15.Temat = "Nieudana płatność za usługę";
            mail15.Nadawca = "rozliczenia@pocztapro.example";

            mail15.Tresc =
                "Dzień dobry,\r\n\r\n" +
                "Nie udało nam się zrealizować " +
                "ostatniej płatności za usługę PocztaPro.\r\n\r\n" +
                "Jeśli korzystasz z płatnej subskrypcji, " +
                "sprawdź aktualny stan rozliczeń " +
                "po samodzielnym uruchomieniu aplikacji.\r\n\r\n" +
                "Nie przesyłaj danych karty płatniczej " +
                "ani hasła w odpowiedzi na tę wiadomość.\r\n\r\n" +
                "Dział rozliczeń PocztaPro";

            mail15.CzyPhishing = false;
            mail15.PoziomTrudnosci = 3;

            mail15.Wyjasnienie =
                "W naszej symulacji jest to bezpieczna wiadomość. " +
                "Dotyczy problemu z płatnością, ale nie zawiera " +
                "linku prowadzącego do formularza płatności " +
                "ani żądania przesłania poufnych danych. " +
                "Zachęca do samodzielnego otwarcia aplikacji. " +
                "W rzeczywistej sytuacji należy dodatkowo " +
                "sprawdzić, czy korzystamy z takiej usługi.";

            lista.Add(mail15);

            return lista;
        }
    }
}
