using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;
using System.Security.Cryptography.X509Certificates;
using Terraria.ID;
using Terraria.Localization;
using 灼镜.Utils;
namespace 灼镜.Projectiles
{
	class SeaTyrant1 : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 38;
			Projectile.height = 38;
			Projectile.aiStyle = 19;
			Projectile.penetrate = -1;
			Projectile.scale = 1.3f;
			Projectile.alpha = 0;

			Projectile.hide = true;
			Projectile.ownerHitCheck = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.tileCollide = false;
			Projectile.friendly = true;
			Projectile.scale = 1f;
		}



		public float movementFactor
		{
			get => Projectile.ai[0];
			set => Projectile.ai[0] = value;
		}


		public override void OnKill(int timeLeft)
		{
			base.OnKill(timeLeft);
			for (int i = 0; i < 10; i++)
			{

				//Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
				// 生成dust
				Dust d = Dust.NewDustDirect(Projectile.position, 30, 30,
					DustID.Water, 1, 1, 100, Color.White, 1.7f);
				// 粒子效果无重力
				d.noGravity = true;
				// 粒子效果初速度乘以二
				d.velocity *= 1.5f;
				// Collision.HitTiles(projectile.position, projectile.velocity, projectile.width, projectile.height);
			}
		}
		public override void AI()
		{

			Player projOwner = Main.player[Projectile.owner];

			Vector2 ownerMountedCenter = projOwner.RotatedRelativePoint(projOwner.MountedCenter, true);
			Projectile.direction = projOwner.direction;
			projOwner.heldProj = Projectile.whoAmI;
			projOwner.itemTime = projOwner.itemAnimation;
			Projectile.position.X = ownerMountedCenter.X - (float)(Projectile.width / 2);
			Projectile.position.Y = ownerMountedCenter.Y - (float)(Projectile.height / 2);

			if (!projOwner.frozen)
			{
				if (movementFactor == 0f)
				{
					movementFactor = 3f;
					Projectile.netUpdate = true;
				}
				if (projOwner.itemAnimation < projOwner.itemAnimationMax / 3)
				{
					movementFactor -= 4f;
				}
				else
				{
					movementFactor += 4f;
				}
			}

			Projectile.position += Projectile.velocity * movementFactor;

			if (projOwner.itemAnimation == 0)
			{
				Projectile.Kill();
			}

			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(135f);

			if (Projectile.spriteDirection == -1)
			{
				Projectile.rotation -= Microsoft.Xna.Framework.MathHelper.ToRadians(90f);
			}
			
		}
	}
}
