using UnityEngine;

namespace BockBock.UI.HUD.Alerts
{
    [CreateAssetMenu(fileName = "AlertSeveritySprites", menuName = "Alert Severity Sprites")]
    public class AlertSeveritySprites : ScriptableObject
    {
        [SerializeField] private Sprite info;
        [SerializeField] private Sprite warning;
        [SerializeField] private Sprite danger;
        [SerializeField] private Sprite defaultSprite;

        public Sprite Get(AlertSeverity severity) => severity switch
        {
            AlertSeverity.Info => info,
            AlertSeverity.Warning => warning,
            AlertSeverity.Danger => danger,
            _ => defaultSprite
        };
    }   
}
