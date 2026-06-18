# VehiclesCollectionConsoleApp - aplikacja konsolowa kolekcji pojazdów 



## Opis 
Program to prosta aplikacja konsolowa w języku C#, napisany przy pomocy programu JetBrains Rider. Przedstawia kilka różnych klas pojazdów. Struktura klas została tak zaprojektowana żeby pozwalała na łatwe dodawanie nowych nietypowych pojazdów(jako klas dziedziczących po klasie bazowej'Vehicle').

Każdy pojazd ma wspólne podstawowe dane:

nazwa
producent
maksymalna prędkość
liczba pasażerów
typ napędu


## Zastosowane mechanizmy OPP

* **Klasa abstrakcyjna (`Vehicle`)**: Jest klasą bazową dla wszystkich rodzajów pojazdów. Przechowuje wspólne właściwości (Nazwa, Producent, Prędkość maksymalna, Liczba pasażerów, Typ napędu). 

* **Dziedziczenie**: Wszystkie konkretne klasy pojazdów (np. `Car`, `Bike`, `Motorboat`) dziedziczą po klasie `Vehicle`, przejmując jej stan i zachowania.

* **Interfejsy (`IDrivable`, `IFlyable`, `ISwimmable`)**: Służą do opisu konkretnych możliwości pojazdów.  Przykładowo, klasa `AmphibiousVehicle` realizuje jednocześnie interfejs `IDrivable` i `ISwimmable`.

* **Metody abstrakcyjne (`Move()`)**: Wymuszają na każdej klasie pochodnej zaimplementowanie własnego  sposobu poruszania się.

* **Metody wirtualne (`Capability()`)**: Posiadają domyślną implementację w klasie bazowej 'Vehicle', która jest nadpisywana (override) w klasach dziedziczących np.'Car'

* **Polimorfizm**: Wszystkie obiekty są przechowywane w jednej wspólnej kolekcji `List<Vehicle>`. Pętla 'foreach' przechodzi po elementach kolekcji, traktując je jednolicie, ale wykonując metody specyficzne dla rzeczywistych typów obiektów.

* **Nadpisanie metody `ToString()`**: Każdy pojazd samodzielnie formatuje i wyświetla swoją pełną specyfikację techniczną oraz możliwości.

## Struktura klas
Każda klasa oraz interfejs zostały wydzielone do osobnych plików kodu źródłowego wg zasady `1 klasa = 1 plik` :
* `Vehicle.cs` – abstrakcyjna klasa bazowa.
* `IDrivable`  - interfejs
* `IFlyable`	 -  interfejs	
* `ISwimmable` -  interfejs
* `Car.cs`, `Bike.cs` – przykładowe pojazdy w ruchu lądowym.
* `Motorboat.cs` – przykładowy pojazd ruchu wodnym.
* `AmphibiousVehicle.cs` – pojazd wodno-lądowy (wielozadaniowy).
* `Program.cs` – główny punkt wejścia do aplikacji, inicjalizacja danych poszczególnych pojazdów i demonstracja polimorfizmu(lista 'Vehicle' ze wszystkimi pojazdami)

# Jak uruchomić aplikację?

1. Otwórz program **JetBrains Rider** lub **Visual Studio** lub **Visual Studio Code**
2. Wybierz kolejno Open => Open Folder => znajdź na dysku folder z repozytorium "VehiclesCollectionConsoleApp"
4. Uruchom aplikację(konsolę) za pomocą przycisku **Run** w IDE

## Jak działa program?

Program tworzy bazę pojazdów z wcześniej wprowadzonymi danymi, a następnie po wciśnięciu **Run** generuje raport dla każdego z pojazdów.

## Jak dodać nowy pojazd?
Dzięki zastosowaniu klas abstrakcyjnych i interfejsów, dodanie nowego pojazdu (przykładowo helikoptera) jest dosyć proste. Trzeba wykonać następujące kroki:

1. **Utwórz nową klasę** (np. `Helicopter.cs`), która będzie dziedziczyć (':') po klasie bazowej `Vehicle`.
2. **Dodaj interfejsy** odpowiadające możliwościom pojazdu (tu będzie `IFlyable`).
3. **Stwórz konstruktor**, który za pomocą słowa kluczowego `base` przekaże podstawowe dane do klasy bazowej.
4. **Nadpisz abstrakcyjną metodę `Move()` oraz opcjonalnie zaktualizuj wirtualną metodę `Capability()`.





## Jan Piróg
Nr albumu 16565