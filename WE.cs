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
        while(true){
            WL.System.Tick.LimitFPS(0, 60 , Update);
            WL.System.Tick.LimitFPS(1, 120, Render);
        }
    }

    /// <summary>
    /// Остановить движок
    /// </summary>
    private static void Stop(){
        Logger.Info("WoowzEngine остановлен!");
    }
}