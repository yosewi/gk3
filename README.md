# GK1-P3 – Przekształcanie obrazu krzywą Beziera

## Obsługa

File → Otwórz wczytuje obraz (PNG, JPG, BMP). Obraz większy niż pole po lewej jest proporcjonalnie zmniejszany, żeby mieścił się bez przewijania.
File → Zapisz jako zapisuje wynik, Edit → Przywróć oryginał (albo przycisk Reset) cofa wszystkie zmiany.
W panelu „Filtry” wybieramy przekształcenie: brak filtra, negacja, zmiana jasności, korekcja gamma, kontrast albo własna funkcja (krzywa Beziera). Parametr filtra ustawiamy polem pod listą.
Tryb „Cały obraz”: przycisk Zastosuj przekształca cały obraz.
Tryb „Pędzel kołowy”: filtr nakłada się, gdy malujemy lewym przyciskiem myszy. Promień pędzla ustawia suwak.
Edytor krzywej: lewy klik w puste miejsce dodaje punkt, przeciąganie przesuwa punkt, prawy klik na punkcie go usuwa. Skrajne punkty można przesuwać tylko w pionie.
Lista „Gotowe krzywe” wczytuje przykładową krzywą do edytora i przełącza filtr na własną funkcję.

Dokumentację otwiera pozycja „Dokumentacja (F1)” na pasku menu albo klawisz F1.

## Przekształcenie obrazu

Każdy filtr to funkcja f: [0, 255] → [0, 255] zapisana jako tablica 256 wartości f(0), …, f(255) (TransformTable).
Funkcję liczymy raz, a dla każdego piksela tylko odczytujemy wynik z tablicy: R' = f(R), G' = f(G), B' = f(B). Ta sama tablica działa na wszystkie trzy kanały, kanał alfa zostaje bez zmian.
Wyniki spoza zakresu przycinamy do 0–255.
Obraz trzymamy w dwóch kopiach: oryginał z pliku i obraz bieżący. Filtr zawsze czyta z oryginału i pisze do bieżącego, więc kolejne zastosowania się nie kumulują.

## Gotowe filtry

Negacja: f(x) = 255 − x.
Zmiana jasności: f(x) = x + c.
Korekcja gamma: f(x) = 255 · (x / 255)^γ.
Kontrast: f(x) = (x − 128) · k + 128.
Dla tych filtrów edytor krzywej pokazuje tylko wykres funkcji.

## Krzywa Beziera

Punkt krzywej to B(t) = Σ bᵢ,ₙ(t) · Pᵢ dla t z [0, 1], gdzie bᵢ,ₙ(t) = C(n, i) · tⁱ · (1 − t)ⁿ⁻ⁱ to wielomiany Bernsteina, a n to liczba punktów minus 1.
Punkty kontrolne są posortowane rosnąco po x, pierwszy leży na x = 0, ostatni na x = 255, a sąsiednie punkty dzieli co najmniej 1. Wtedy x(t) rośnie, więc krzywa jest wykresem funkcji.
Krzywa jest dana przez t, a potrzebujemy y dla danego x. Liczymy 2048 próbek krzywej, dla każdego x = 0, …, 255 szukamy odcinka między próbkami, na którym leży x, i interpolujemy y liniowo. Próbki przechodzimy tylko raz, bo x i x(t) rosną.

## Gotowe krzywe

Identyczność, negacja, rozjaśnienie, przyciemnienie, większy kontrast (krzywa S), mniejszy kontrast i fala (solaryzacja).
Wybór z listy tworzy nową krzywą, więc edycja nie zmienia wzorca.

## Pędzel kołowy

Pędzel zmienia piksele w kole (x − xs)² + (y − ys)² ≤ r² wokół kursora, przyciętym do granic obrazu.
Przy szybkim ruchu myszy kolejne pozycje są daleko od siebie, więc ruch od A do B maluje wszystkie piksele w odległości ≤ r od odcinka AB (rzut piksela na odcinek i odległość od rzutu).
Koło wokół A zostało pomalowane poprzednim ruchem, więc je pomijamy i liczymy tylko nowy kawałek śladu. Dzięki temu duży pędzel nie spowalnia malowania.
Tablicę filtra liczymy raz na początku pociągnięcia. Piksele liczymy z oryginału, więc wielokrotne malowanie w tym samym miejscu daje ten sam wynik.

## Histogram

Dla kanałów R, G i B liczymy, ile pikseli ma każdą wartość 0–255 (jeden przebieg po obrazie).
Histogram odświeżamy po wczytaniu obrazu, po Zastosuj, po Resecie i po zakończeniu pociągnięcia pędzlem.
Krok podziałki osi y wybieramy z ciągu 1, 2, 5, 10, 20, 50, …, tak żeby wyszło około 5 linii. Lewy margines wykresu dopasowujemy do najdłuższego podpisu.
