using WLO;
using Version = WLO.Version;

namespace WoowzEngine;

public static class WE{
    /// <summary>
    /// Запускает WoowzEngine
    /// </summary>
    public static void Initialize(ProjectInfo? GameInfo = null){
        try{
            ProjectInfo GameInfo__ = GameInfo ?? new ProjectInfo("WoowzEngine Game");
            
            WL.Core.SetProjectInfo(GameInfo__, new ProjectInfo("WoowzEngine", new Version(/* нужно будет тут указать woowzengine */), "Woowz11", "Soon..."));
        }catch(Exception e){
            throw new Exception("Произошла ошибка при запуске WoowzEngine!", e);
        }
    }
}