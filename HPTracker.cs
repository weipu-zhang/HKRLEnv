/*
 * HPTracker Component
 * 
 * This component is attached to each enemy GameObject to monitor and track their health changes.
 * It continuously checks the enemy's HP every frame and logs any changes for the RL environment.
 * 
 * Workflow:
 * 1. Awake(): Initialize and record the enemy's initial HP and max HP
 * 2. FixedUpdate(): Check for HP changes every frame
 * 3. When HP changes, log the event with format: <EnemyHealthChange>|<name>|<currentHP>|<deltaHP>
 * 
 * Modified from EnemyHPBar
 * https://github.com/ricardosouzag/Enemy-HP-Bars/blob/master/src/BossHPBar.cs
 */

namespace HKRLEnvNamespace
{
    public class HPTracker : UnityEngine.MonoBehaviour
    {
        public HealthManager healthManager;
        public int previousHP;
        public int maxHP;
        public string sceneName;

        public void Awake()
        {
            /*
             * Called on HKRLEnv::OnEnableEnemy
             */
            healthManager = gameObject.GetComponent<HealthManager>();
            previousHP = healthManager.hp;
            maxHP = healthManager.hp;
            
            // Record the scene where this enemy spawned
            sceneName = HKRLEnv.GetCurrentScene();
        }

        private void FixedUpdate()
        {
            if (healthManager.hp != previousHP)
            {
                int delta = previousHP - healthManager.hp;
                CustomFileLogger.DualLog($"<EnemyHealthChange>|<{gameObject.name}>|<{healthManager.hp}>|<{-1 * delta}>");
                previousHP = healthManager.hp;
            }
        }

        private void OnDestroy()
        {
            /*
             * Called when the GameObject is destroyed
             * This ensures we catch the final state even if FixedUpdate misses it
             */
            if (healthManager != null && previousHP > 0 && healthManager.hp <= 0)
            {
                int delta = previousHP - healthManager.hp;
                CustomFileLogger.DualLog($"<EnemyHealthChange>|<{gameObject.name}>|<{healthManager.hp}>|<{-1 * delta}>");
            }
        }
    }
}
