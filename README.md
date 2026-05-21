# War Game (Jocul de Cărți „Război”)

O aplicație desktop interactivă ce implementează clasicul joc de cărți „Război”, dezvoltată în **C#** folosind **Windows Forms** și bazată pe principiile **Programării Orientate pe Obiecte (OOP)**.

---

## Despre Joc și Reguli

Jocul simulează o bătălie rapidă de cărți între doi jucători:
1. **Inițializare:** Un pachet standard de 52 de cărți (aranjate pe suite: *Inimă, Romb, Treflă, Pică* și ranguri: *2-10, J, Q, K, A*) este generat și amestecat aleatoriu.
2. **Împărțire:** Cărțile sunt distribuite în mod egal (câte 26) în mâna fiecărui jucător (`Hand`).
3. **Desfășurare runda:** La fiecare apăsare de buton, ambii jucători pun la bătaie prima carte din mână. Jucătorul cu cartea de valoare mai mare câștigă runda, iar ambele cărți sunt salvate în teancul său de cărți câștigate (`WonCards`).
4. **Egalitate:** Dacă valorile sunt egale, cărțile puse în joc sunt împărțite în mod egal (fiecare își primește cartea înapoi în teancul de câștiguri).
5. **Finalul Jocului:** Când ambii jucători termină cărțile din mână, se numără cărțile din `WonCards`. Jucătorul cu cele mai multe cărți câștigate este declarat învingător.

---

## Structura Proiectului & OOP

Codul este organizat modular în namespace-ul `War_Game.Classes`, reflectând entitățile din lumea reală:

### Clasele Principale
* `Card` – Încapsulează proprietățile unei singure cărți: `Suit` (Suita), `Rank` (Numărul/Simbolul) și `Value` (Valoarea numerică de la 2 la 14 pentru calcule logice).
* `Player` – Gestionează starea unui jucător. Reține numele, lista de cărți din mână (`Hand`) și lista de cărți câștigate (`WonCards`). Deține metode cheie precum `PlayCard()` (tragerea cărții de sus) și `AddWonCards()`.
* `WarGame` – **Nucleul jocului (Engine-ul).** Controlează pachetul principal, logica de amestecare dinamică utilizând `LINQ` (`OrderBy(x => random.Next())`), distribuirea cărților și evaluarea fiecărei runde prin `PlayRound()`.
* `Form1` – Clasa din stratul de prezentare (UI) care intermediază interacțiunea utilizatorului cu motorul jocului prin evenimentele butoanelor (`btnStartGame` și `btnPlayRound`), afișând rezultatele prin ferestre de tip `MessageBox`.

### Concepte OOP Aplicate
* **Încapsulare:** Starea internă a pachetului și a jucătorilor este protejată. Datele sunt modificate controlat prin proprietăți cu `get; set;` și metode dedicate, prevenind alterarea stării jocului din exterior.
* **Separarea Responsabilităților (Separation of Concerns):** Logica pură a jocului (`WarGame`) este complet independentă de interfața grafică (`Form1`). Form-ul doar apelează metodele și afișează string-urile rezultate, facilitând o eventuală portare a jocului pe o altă platformă (ex. Consolă sau Web).

---

## Tehnologii Utilizate

* **Limbaj de programare:** C# (.NET)
* **Tehnologie GUI:** Windows Forms (WinForms)
* **Elemente core:** LINQ (pentru algoritmul de shuffle), Liste Generice (`List<T>`)

---

## Cum se rulează proiectul

1. Asigură-te că ai instalat **Visual Studio 2022** (cu componenta *.NET Desktop Development*).
2. Clonează acest repository în mașina ta locală:
   ```bash
   git clone [https://github.com/utilizator/War_Game.git](https://github.com/utilizator/War_Game.git)
