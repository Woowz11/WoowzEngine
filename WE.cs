using WLO;

namespace WoowzEngine;

public static class WE{
    /// <summary>
    /// Запустить движок
    /// </summary>
    public static void Start(string GameName){
        WL.WoowzLib.Start(new WoowzLibInfo(Name: GameName, Engine: "WoowzEngine"));

        WL.WoowzLib.OnStop += WE.Stop;
        
        Logger.Info("Запущен WoowzEngine!");
    }

    /// <summary>
    /// Создаёт цикл
    /// <param name="Update">Обновляет программу</param>
    /// <param name="Render">Рендерит программу</param>
    /// </summary>
    public static void CreateCycle(Action<TickData> Update, Action<TickData> Render){
        while(WE.GameDoCycle()){
            WL.System.Tick.LimitFPS(0, 60 , TD => {
                Update(TD);
            });
            WL.System.Tick.LimitFPS(1, 120, TD => {
                WL.WoowzLib.Update();
                
                Render(TD);
            });
        }
    }

    /// <summary>
    /// Создаёт главное окно
    /// </summary>
    /// <returns>Окно</returns>
    public static Window CreateMainWindow(){
        if(MainWindow != null){ throw new Exception("Главное окно уже существует!"); }
        
        MainWindow = new Window(BackgroundColor: ColorB.Red);
        
        RenderPanel RenderPanel = new RenderPanel();
        
        MainWindow.Add(RenderPanel);
        
        return MainWindow;
    }
    
    /// <summary>
    /// Главное окно
    /// </summary>
    public static Window MainWindow{ get; private set; }

    /// <summary>
    /// Остановить движок
    /// </summary>
    private static void Stop(){
        Logger.Info("WoowzEngine остановлен!");
    }

    /// <summary>
    /// Игра продолжает цикл?
    /// </summary>
    private static bool GameDoCycle(){
        bool DoCycle = false;

        foreach(Window Window in WL.Window.Windows){
            DoCycle |= Window.Alive;
        }
        
        return DoCycle;
    }
}