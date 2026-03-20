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
            
            WL.Logger.Initialize();
        }catch(Exception e){
            throw new Exception("Произошла ошибка при запуске WoowzEngine!\nИнформация: " + Metadata, e);
        }
    }
}