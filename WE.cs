using WLO;
using Version = WLO.Version;

namespace WoowzEngine;

public static class WE{
    /// <summary>
    /// Запускает WoowzEngine
    /// </summary>
    public static void Initialize(ProjectMetadata? Metadata = null){
        try{
            ProjectMetadata GameMetadata = Metadata ?? new ProjectMetadata("WoowzEngine Game");

            WL.Core.Metadata = (GameMetadata, new ProjectMetadata("WoowzEngine", new Version(/* нужно будет тут указать woowzengine */), "Woowz11", "Soon..."));
            
            // Ошибка, при изменении информации об ядре
            WL.Core.OnMetadataChanged += (Project, Engine) => Engine.HasValue ? throw new Exception("Нельзя изменить информацию об ядре!") : (Project, Engine);
            
            WL.Core.EnableAutoTerminate();
            WL.Core.OnTerminate += Terminate;
            
            WL.Logger.Initialize();
            
            Logger.Info("Запущен WoowzEngine " + WL.Core.Metadata.Engine.Value.Version + "\nИгра: " + WL.Core.Metadata.Project.Name + " " + WL.Core.Metadata.Project.Version);
        }catch(Exception e){
            throw new Exception("Произошла ошибка при запуске WoowzEngine!\nИнформация: " + Metadata, e);
        }
    }

    /// <summary>
    /// Остановка WoowzEngine
    /// </summary>
    private static void Terminate(){
        Logger.Info("Завершение работы!");
    }
}