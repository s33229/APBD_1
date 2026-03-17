## 1. Kiedy Git wykona fast-forward, a kiedy powstaje merge commit?

Git wykonuje fast-forward, gdy gałąź docelowa nie zmieniła się od czasu utworzenia gałęzi pobocznej

## 2. Czym w praktyce różni się merge od rebase?

Merge zachowuje rozgałęzienia i tworzy commit scalający, podczas gdy rebase na nowo tworzy commity na szczycie gałęzi docelowej tworząc liniową historię

## 3. W jaki sposób został rozwiązany konflikt w Twoim repozytorium?

Utworzyłem nową wersję kodu z dwóch konfliktujących ze sobą wersji:

z *Console.Write(">>" + calculator.GetResult());* oraz *Console.Write(":> " + calculator.GetResult());* powstało: *Console.Write("::>" + calculator.GetResult());*
