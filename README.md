# ACC Fuel Calculator (WpfApp1)

Krátký návod k projektu — jednoduchá WPF aplikace pro odhad potřebného množství paliva v Assetto Corsa Competizione (ACC).

## Přehled
Aplikace umožňuje:
- Vybrat auto (přednastavený seznam v `WpfApp1\Models\Car.cs`).
- Vybrat trať s její délkou v km (`WpfApp1\Models\Track.cs`).
- Zadávat spotřebu jako `l / kolo` nebo `l / 100 km` (přepočítá se podle délky tratě).
- Zadat počet kol, přidat rezervu (procenta nebo litry) a zvolit zaokrouhlení.
- Zobrazit přehledný výpočet výsledného množství paliva.

## Požadavky
- Visual Studio 2022 (nebo novější)
- .NET 8 SDK (projekt targetuje .NET 8)
- C# 12

## Instalace a spuštění
1. Otevři řešení ve Visual Studiu: __File > Open > Project/Solution__ a otevři `WpfApp1.sln`.
2. Vyber konfiguraci (Debug/Release) a platformu.
3. Sestav projekt: __Build > Build Solution__.
4. Spusť aplikaci: __Debug > Start Debugging__ (nebo __Debug > Start Without Debugging__).

## Použití
1. V levém panelu vyber auto z rozbalovacího seznamu.
2. Spotřebu můžeš upravit ručně; zvol jednotku (`l / kolo` nebo `l / 100 km`).
   - Pokud zvolíš `l / 100 km`, vyber trať — aplikace přepočítá `l/kolo = (l/100km) * (délka tratě / 100)`.
3. Zadej počet kol a volitelně přidej rezervu (procenta nebo litry).
4. Zvol způsob zaokrouhlení a klikni na `Spočítat`.
5. Výsledek se zobrazí v pravém panelu.

## Data (auta a tratě)
- Přednastavené seznamy aut a tratí jsou v:
  - `WpfApp1\Models\Car.cs`
  - `WpfApp1\Models\Track.cs`
- Hodnoty spotřeby a délky tratí jsou orientační a nejsou oficiální telemetrií ACC. Pokud chceš přesné oficiální hodnoty, doporučuji importovat nebo upravit data ručně.

Jak přidat/změnit auto nebo trať:
- Otevři `WpfApp1\Models\Car.cs` nebo `WpfApp1\Models\Track.cs` a přidej/upevni položku v seznamu v `MainWindow.xaml.cs`.
- Nebo rozšíříme UI o editor pro úpravy a uložení dat do lokálního JSON/CSV (rád to doplním).

Příklad zápisu auta:
