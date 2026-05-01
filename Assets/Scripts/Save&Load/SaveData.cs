using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    // Player position & health
    public float playerHealth;
    public float playerX;
    public float playerY;

    // Ammo
    public int currentAmmo;

    // Wave & score
    public int score;
    public int wave;

    // PlayerStats
    public int currentLevel;
    public float currentXP;
    public float xpToNextLevel;
    public float damage;
    public float fireRate;
    public float moveSpeed;
    public float maxHealth;
    public int pierce;

    // Weapon magazine
    public int magazineSize;

    public int ammoMain;
    public int ammoSecondary;
    public int ammoShotgun;
    public int currentWeaponIndex;

    public int magazineMain;
    public int magazineSecondary;
    public int magazineShotgun;
    public ZombieData[] zombies;

}