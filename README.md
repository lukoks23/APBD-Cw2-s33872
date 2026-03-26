Wszelkie działania w demonstracji wyjasnione komentarzami.
Kod został podzielony na wyjątki, serwisy, użytkowników i urządzenia.
Mój pomysł za tym był taki by podzielić to wszystko wg ich celów i zadań.

Wszystko co ma mieć unikalne id tworzy je na podstawie autonumeracji zrobionej w polu statycznym klasy, przy czym część klas ma jeszcze własny przedrostek.
Większość rzeczy wskazanych w poleceniu uzyskuje się za pomocą properties.

Wyliczanie kary odbywa się na podstawie mnożenia stawki za dzień przez ilość dni zwłoki (przy czym zrobiłem pewne uproszczenie, czyli że jeśli zwłoka by była liczona w latach to każdy rok jest liczony jako 365 dni, więc pomijam lata przystępne)