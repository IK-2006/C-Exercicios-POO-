Jogo ResidenteEvil = new Jogo("Resident Evil 4", "Survival Horror", 99.90);
Jogo GodOfWar = new Jogo("God of War", "Ação/Aventura", 149.90);

Catalogo catalogo = new Catalogo();
catalogo.AdicionarJogo(ResidenteEvil);
catalogo.AdicionarJogo(GodOfWar);

catalogo.ListarJogos();