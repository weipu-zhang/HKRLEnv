namespace HKRLEnvNamespace
{
    public class HKRLEnv : Modding.Mod
    {
        private static string currentScene = "";

        public override void Initialize()
        {
            Modding.ModHooks.AfterTakeDamageHook += AfterTakeDamage;
            Modding.ModHooks.BeforeAddHealthHook += BeforeAddHealth;
            Modding.ModHooks.OnEnableEnemyHook += OnEnableEnemy;
            
            // Subscribe to scene change events
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += OnSceneChanged;
            
            CustomFileLogger.DualLog("HKRL Env Mod loaded");
        }

        private void OnSceneChanged(UnityEngine.SceneManagement.Scene fromScene, UnityEngine.SceneManagement.Scene toScene)
        {
            /*
             * Called when scene changes
             * Logs the scene name to help identify battle arenas
             */
            currentScene = toScene.name;
            
            // Only log gameplay scenes (not menu scenes)
            if (GameManager.instance != null && GameManager.instance.IsGameplayScene())
            {
                CustomFileLogger.DualLog($"<SceneChanged>|<{currentScene}>");
            }
        }

        // Helper method to get current scene name
        public static string GetCurrentScene()
        {
            if (GameManager.instance != null)
            {
                return GameManager.instance.GetSceneNameString();
            }
            return currentScene;
        }

        private bool OnEnableEnemy(UnityEngine.GameObject obj, bool isAlreadyDead)
        {
            /*
             * Enemy spawn
             * Modified from EnemyHPBar
             * https://github.com/ricardosouzag/Enemy-HP-Bars/blob/adc0052b4fa0f9c25b73c19b1088ae8ba85b7497/src/EnemyHPBar.cs#L142
             */
            HealthManager healthManager = obj.GetComponent<HealthManager>();
            
            // Check if HPTracker is already attached to prevent duplicate tracking
            if (healthManager.gameObject.GetComponent<HPTracker>() == null)
            {
                int enemyHP = healthManager.hp;
                CustomFileLogger.DualLog($"<EnableEnemy>|<{obj.name}>|<{enemyHP}>");
                healthManager.gameObject.AddComponent<HPTracker>();
            }
            
            return isAlreadyDead;
        }
        
        private int AfterTakeDamage(int hazardType, int damageAmount)
        {
            // Damage to the player
            int currentHealth = PlayerData.instance.health - damageAmount;
            CustomFileLogger.DualLog($"<DamageTaken>|<{currentHealth}>|<{-1 * damageAmount}>");
            return damageAmount;
        }

        
        private int BeforeAddHealth(int amount)
        {
            // Heal the player
            int currentHealth = PlayerData.instance.health + amount;
            CustomFileLogger.DualLog($"<Heal>|<{currentHealth}>|<{amount}>");
            return amount;
        }
    }
}