#if UNITY_EDITOR || UNITY_STANDALONE

using UnityEngine;
using DG.Tweening;
using Hung;

namespace _Scripts.Extension
{
    public class QC : MonoBehaviour
    {
        public static QC instance;
        public GameObject[] UI;
        public bool isAllowKeyCode = false;

        [SerializeField] Transform parentDifLevel;

        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            //PlayerPrefs.SetInt("Tcoins", 999999);
        }

        private void Update()
        {
            if (isAllowKeyCode) return;
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.F))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1920, 1080, true);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.G))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1080, 1920, true);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.V))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1080, 1080, true);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.N))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1350, 1080, true);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.B))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1080, 1350, true);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.F))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1920, 1080, false);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.G))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1080, 1920, false);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.V))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1080, 1080, false);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.N))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1350, 1080, false);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }
            if (!isAllowKeyCode && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKey(KeyCode.B))
            {
                isAllowKeyCode = true;
                Screen.SetResolution(1080, 1350, false);
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
                return;
            }

            if (!isAllowKeyCode && Input.GetKeyDown(KeyCode.R))
            {
                SurvivorHuman.moveForceAbilityMultiplier = 2;
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }

            if (!isAllowKeyCode && Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.C))
            {
                SaveManager.RemoveData(StaticConstants.PlayerSaveDataPath);
                SaveManager.RemoveData(StaticConstants.SubscriptionLocalDataPath);
                DataLoader.Instance.InitializePlayerData();
                PlayerPrefs.DeleteAll();
                PlayerPrefs.Save();
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }

            if (!isAllowKeyCode && Input.GetKeyDown(KeyCode.U))
            {
                foreach(var item in UI)
                {
                    item.gameObject.SetActive(!item.activeSelf);
                }
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }

            if (!isAllowKeyCode && Input.GetKeyDown(KeyCode.Q))
            {
                SpawnManager.instance.OneMoreParashute();
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }

            if (!isAllowKeyCode && Input.GetKeyDown(KeyCode.E))
            {
                GameManager.instance.KillAll();
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }

            if (!isAllowKeyCode && Input.GetKeyDown(KeyCode.T))
            {
                SpawnManager.instance.OneMoreParashute();
                GameManager.instance.Go();
                UIIngameController.Instance.UIGameOver.Hide();
                Time.timeScale = 1;
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }

            if (!isAllowKeyCode && Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.M))
            {
                DataLoader.playerData.money += 500000000000000;
                isAllowKeyCode = true;
                DOVirtual.DelayedCall(0.5f, delegate { isAllowKeyCode = false; });
            }
        }
    }
}

#endif 