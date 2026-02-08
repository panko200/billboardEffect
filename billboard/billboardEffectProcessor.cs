using billboard;
using System;
using System.Numerics;
using Vortice.Direct2D1;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Player.Video;

namespace Billboard
{
    internal class BillboardEffectProcessor : IVideoEffectProcessor
    {
        private readonly BillboardEffect _item;
        private ID2D1Image? _input;

        public BillboardEffectProcessor(BillboardEffect item)
        {
            _item = item;
        }

        public DrawDescription Update(EffectDescription desc)
        {
            if (_input == null) return desc.DrawDescription;

            // 1. カメラ行列（ビュー行列）を取得
            var viewMatrix = desc.DrawDescription.Camera;

            // 2. カメラの逆行列（ワールド姿勢行列）を取得
            if (!Matrix4x4.Invert(viewMatrix, out Matrix4x4 invView))
                return desc.DrawDescription;

            float finalX = desc.DrawDescription.Rotation.X;
            float finalY = desc.DrawDescription.Rotation.Y;
            float finalZ = desc.DrawDescription.Rotation.Z;

            // ラジアン変換用定数
            float r2d = 180.0f / (float)Math.PI;

            // ユーザー設定のフラグ
            bool x = _item.IsX;
            bool y = _item.IsY;
            bool z = _item.IsZ;

            // ---------------------------------------------------------
            // 8パターン分岐
            // スマートな方法は諦め、泥臭く各パターンの最適解を実装する
            // ---------------------------------------------------------

            if (!x && !y && !z)
            {
                // [パターン1: なし]
                // 何もしない
            }
            else if (x && y && z)
            {
                // [パターン2: XYZ (All)]
                // 既存の全軸追従（正常動作）
                ExtractEulerAnglesForYMM4(invView, out float bx, out float by, out float bz);
                finalX = bx;
                finalY = by;
                finalZ = bz;
            }
            else if (!x && y && !z)
            {
                // [パターン3: Yのみ]
                // 既存のY軸追従（正常動作）

                float forwardX = invView.M31;
                float forwardZ = invView.M33;
                float yAngle = (float)Math.Atan2(forwardX, forwardZ) * r2d;
                finalY = -yAngle;

            }
            else if (x && !y && !z)
            {
                // [パターン4: Xのみ] - 修正版
                // Sqrtを使わず、Allモードと同じAtan2方式を採用することで、
                // カメラが背面に回った時（90～270度）も正しく追従（逆立ち正対など）させる。
                // ExtractEulerAnglesForYMM4 の x 計算ロジックを流用。

                float xRad = (float)Math.Atan2(-invView.M32, invView.M33);

                // YMM4の回転符号に合わせて反転
                finalX = -xRad * r2d;

            }
            else if (!x && !y && z)
            {
                // [パターン5: Zのみ] - 修正版
                // ExtractEulerAnglesForYMM4 の z 計算ロジック（M21, M11）を流用。
                // これにより軸の定義ズレを防ぐ。

                float zRad = (float)Math.Atan2(-invView.M12, invView.M11);

                // YMM4の回転符号に合わせて反転
                finalZ = -zRad * r2d;

            }
            else if (x && y && !z)
            {
                // [パターン6: XY]
                ExtractEulerAnglesForYMM4(invView, out float bx, out float by, out float bz);
                finalX = bx;
                finalY = by;
                finalZ = bz;

                // 3. Z（傾き）はカメラを無視し、アイテムの元の値を維持。
                finalZ = desc.DrawDescription.Rotation.Z;
            }
            else if (!x && y && z)
            {
                // [パターン7: YZ]
                ExtractEulerAnglesForYMM4(invView, out float bx, out float by, out float bz);
                finalX = bx;
                finalY = by;
                finalZ = bz;

                // 3. Z（傾き）はカメラを無視し、アイテムの元の値を維持。
                finalX = desc.DrawDescription.Rotation.X;
            }
            else if (x && !y && z)
            {
                // [パターン8: ZX]
                ExtractEulerAnglesForYMM4(invView, out float bx, out float by, out float bz);
                finalX = bx;
                finalY = by;
                finalZ = bz;

                // 3. Z（傾き）はカメラを無視し、アイテムの元の値を維持。
                finalY = desc.DrawDescription.Rotation.Y;
            }

            // 3. 計算結果を反映
            return desc.DrawDescription with
            {
                Rotation = new Vector3(finalX, finalY, finalZ)
            };
        }

        private void ExtractEulerAnglesForYMM4(Matrix4x4 m, out float x, out float y, out float z)
        {
            float r2d = 180.0f / (float)Math.PI;

            // 1. 行列のM31成分からY回転を抽出
            float sinY = Math.Clamp(m.M31, -1f, 1f);
            y = (float)Math.Asin(sinY);

            // 2. ジンバルロック（垂直真上・真下）の判定
            if (Math.Abs(m.M31) < 0.9999f)
            {
                x = (float)Math.Atan2(-m.M32, m.M33);
                z = (float)Math.Atan2(m.M21, m.M11);
            }
            else
            {
                // ジンバルロック時
                x = (float)Math.Atan2(m.M12, m.M22);
                z = 0;
            }

            // 3. ラジアンを度数法に変換して代入（符号反転）
            x = -x * r2d;
            y = -y * r2d;
            z = -z * r2d;
        }

        public ID2D1Image? Output => _input;
        public void SetInput(ID2D1Image? input) => _input = input;
        public void ClearInput() => _input = null;
        public void Dispose() { }
    }
}