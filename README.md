# GK1-P3 - Przekształcanie obrazu krzywą Beziera

## Obsługa

File, Otwórz wczytuje obraz (PNG, JPG, BMP). Obraz większy niż pole po lewej jest proporcjonalnie zmniejszany.
File, Zapisz jako zapisuje wynik. Edit, Przywróć oryginał albo przycisk Reset cofa wszystkie zmiany.
W panelu Filtry wybieramy przekształcenie: negacja, zmiana jasności, korekcja gamma, kontrast albo własna funkcja (krzywa Beziera).
Tryb Cały obraz: przycisk Zastosuj przekształca cały obraz.
Tryb Pędzel kołowy: filtr nakłada się, gdy malujemy lewym przyciskiem myszy. Promień ustawia suwak.
Edytor krzywej: lewy klik w puste miejsce dodaje punkt, przeciąganie przesuwa punkt, prawy klik usuwa punkt.
Lista Gotowe krzywe wczytuje przykładową krzywą do edytora.

Dokumentację otwiera przycisk Dokumentacja na pasku menu albo klawisz F1.

## Przekształcenie obrazu

Każdy filtr to tablica 256 wartości: dla każdej wartości kanału od 0 do 255 zapisujemy, na co ją zamienić.
Tablicę liczymy raz, a potem dla każdego piksela tylko odczytujemy z niej nowe wartości R, G i B.
Obraz trzymamy w dwóch kopiach: oryginał i obraz bieżący. Filtr zawsze czyta z oryginału, więc się nie kumuluje.

## Krzywa Beziera

Punkt krzywej to suma punktów kontrolnych pomnożonych przez wagi z wielomianów Bernsteina.
Punkty kontrolne są posortowane po x, a skrajne leżą na x = 0 i x = 255, więc krzywa jest wykresem funkcji.
Żeby zamienić krzywą na tablicę, liczymy 2048 punktów krzywej i dla każdego x odczytujemy y z interpolacji liniowej między sąsiednimi punktami.

## Pędzel kołowy

Pędzel zmienia piksele w kole wokół kursora.
Ruch myszy maluje wszystkie piksele blisko odcinka od poprzedniej pozycji, więc przy szybkim ruchu ślad nie ma dziur.
Koło z poprzedniej pozycji jest już pomalowane, więc liczymy tylko nowy kawałek śladu.

## Histogram

Dla kanałów R, G i B liczymy, ile pikseli ma każdą wartość od 0 do 255.
Histogram odświeżamy po każdej zmianie obrazu, a przy pędzlu po puszczeniu przycisku myszy.

## Generowany obraz

Przycisk Wygeneruj obraz na pasku menu tworzy obraz z trzema paskami: czerwony, zielony i niebieski przechodzący w biel. Paski leżą jeden pod drugim bez przerw, a po prawej są podpisy wierszy.
Każdy pasek ma 4 wiersze po 32 poziomy, interpolowane w RGB, HSV, Lab i Oklab. Ekran traktujemy jako sRGB.
Oba kolory zamieniamy na daną przestrzeń, interpolujemy liniowo każdą składową i wracamy do sRGB. Kolory spoza zakresu przycinamy.
Lab i Oklab liczymy z liniowego RGB, czyli po usunięciu krzywej gamma sRGB. W Lab biel odniesienia jest taka jak na wykładzie: X = 94,81, Y = 100, Z = 107,3.
W HSV biały nie ma odcienia, więc bierze odcień drugiego koloru. Dla tych kolorów HSV daje wtedy to samo co RGB.
Wygenerowany obraz można dalej przekształcać filtrami i zapisać.
