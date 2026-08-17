# League of Legends Worlds 2025 Manager

**Fejlesztő:** Proszenyák Máté

### A projekt rövid leírása

A Windows Forms asztali alkalmazásom a League of Legends idei világbajnokságának mérkőzésein alapszik[cite: 4], de a kódolási struktúra révén bármilyen másik LoL bajnokság adataival is működne. A program segítségével lehet új játékosokat különböző csapatokba felvenni és törölni, emellett könnyen átláthatóan megtekinthetőek a meccsek és a csapatok adatai[cite: 4]. A nyerteseket egy Excel munkafüzetbe is lehet exportálni későbbi elemzés céljából[cite: 4].

### Adatbázis és Háttér

Az adatbázis a 2025-ös League of Legends Worlds valós adatait tartalmazza mintaadatok gyanánt (Forrás: [gol.gg](https://gol.gg/tournament/tournament-matchlist/Worlds%202025%20Main%20Event/))[cite: 4]. 

Három fő relációs táblát tartalmaz[cite: 4]:
* **Players:** Tartalmazza a játékosok IGN-jét (in-game nevét), csapatát és szerepét[cite: 4].
* **Teams:** Itt láthatók a csapatok és azok régiói[cite: 4].
* **Matches:** Az idei meccsek csapatait, eredményeit, dátumát és fázisát tartalmazza[cite: 4].

**Technikai részletek:**
- Az adatbázis saját **Azure SQL** szerveren fut[cite: 4].
- A táblák között megfelelő Entity Framework kapcsolatok (idegen kulcsok) és kényszerek (Constraints) vannak definiálva az adatintegritás érdekében[cite: 4].
- Az adatbázis-kapcsolathoz a `Scaffold-DbContext` technológiát használtam[cite: 4].

![adatbazis](kepek/image.png)

![constraint](kepek/imag2.png)

### Kliens Alkalmazás (Windows Forms)

##### Felhasználói Felület és Navigáció

![megerosites](kepek/gif1.gif)

- **Biztonságos kilépés:** Az alkalmazásból a kilépés csak megerősítő kérdés után lehetséges a véletlen adatvesztés elkerülése érdekében[cite: 4].
- **Dinamikus UI:** Az alkalmazás elrendezése gombok lenyomására `UserControl`-okat tölt be egy központi `Panel` vezérlőbe[cite: 4].
- **Reszponzivitás:** A beépített horgonyoknak (Anchors) köszönhetően az ablak átméretezésekor a felület kitölti a rendelkezésre álló területet[cite: 4].

##### Adatok megjelenítése és szűrése `ListBox`-ban

![listbox](kepek/gif2.gif)

- Az adatok megjelenítése mellett lehetőség van `TextBox`-on keresztül, valós időben és dinamikusan szűrni a listázott rekordokat[cite: 4].

##### Adatok megjelenítése `DataGridView`-ban

![dgv](kepek/gif3.gif)

- A rács adatforrását az Entity Framework modellekből származó saját osztályok adják[cite: 4].
- A külső kulcsok (Foreign Keys) felhasználóbarát megjelenítése és kezelése `DataGridViewComboBoxColumn` segítségével történik[cite: 4].

##### Adatkötés `BindingSource`-on keresztül

![bindingsource](kepek/gif4.gif)

- Az adatok szinkronizációját az UI és a háttér között a `BindingSource` biztosítja[cite: 4].
- Erre nem csak a listázó elemek, hanem a szerkesztő vezérlők (pl. `TextBox`, `ComboBox`) is rá vannak kötve, így a kiválasztott elem részletei azonnal szerkeszthetővé válnak[cite: 4].

##### Új rekord rögzítése és Validáció

![add](kepek/gif5.gif)

- Új rekord (pl. játékos) rögzítése dedikált felugró űrlapon keresztül történik *Ok* és *Mégse* gombokkal[cite: 4].
- Az űrlap legördülő dobozon keresztül beállítható idegen kulcsot (csapatválasztó) is tartalmaz[cite: 4].
- **Validáció:** A rendszer ellenőrzi a megadott adatokat. A kitöltési hibákat az `ErrorProvider` vizuálisan is jelzi a felhasználónak. Hibás vagy hiányos kitöltés esetén az *Ok* gomb nem engedélyezi az adatbázisba történő mentést[cite: 4].

#####  Rekord törlése

![del](kepek/gif6.gif)

- A kiválasztott rekordok törlése lehetséges, amely minden esetben a felhasználó biztonsági megerősítéséhez van kötve[cite: 4].

##### Excel munkafüzet exportálása (ClosedXML)

![excel](kepek/gif7.gif)

- Lehetőség van a mérkőzések győzteseinek kimentésére natív `.xlsx` Excel munkafüzetbe[cite: 4]. 
- Az exportálás kódból történik, oszlopszélesség-igazítással és egyedi formázásokkal ellátva[cite: 4].

##### Algoritmikus adatfeldolgozás

![algoritmus](kepek/gif8.gif)

- Az alkalmazás egy egyedi algoritmust is használ, amely az adatbázisban tárolt meccseredmények (Score stringek) feldolgozásával képes meghatározni és leválogatni az adott mérkőzések győzteseit[cite: 4].