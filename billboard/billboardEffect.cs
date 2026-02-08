using Billboard;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Exo;
using YukkuriMovieMaker.Player.Video;
using YukkuriMovieMaker.Plugin.Effects;

namespace billboard
{
    [VideoEffect("ビルボード", ["描画"], ["billboard"])]
    public class BillboardEffect : VideoEffectBase
    {
        public override string Label => "ビルボード";

        [Display(GroupName = "軸設定", Name = "X軸 (ピッチ)", Description = "縦方向（見上げる/見下ろす）の追従を有効にします。")]
        [ToggleSlider]
        public bool IsX { get => isX; set => Set(ref isX, value); }
        private bool isX = true;

        [Display(GroupName = "軸設定", Name = "Y軸 (ヨー)", Description = "横方向（左右）の追従を有効にします。")]
        [ToggleSlider]
        public bool IsY { get => isY; set => Set(ref isY, value); }
        private bool isY = true;

        [Display(GroupName = "軸設定", Name = "Z軸 (ロール)", Description = "回転（傾き）の追従を有効にします。")]
        [ToggleSlider]
        public bool IsZ { get => isZ; set => Set(ref isZ, value); }
        private bool isZ = true;

        protected override IEnumerable<IAnimatable> GetAnimatables() => Array.Empty<IAnimatable>();

        public override IEnumerable<string> CreateExoVideoFilters(int keyFrameIndex, ExoOutputDescription exoOutputDescription)
        {
            return Array.Empty<string>();
        }

        public override IVideoEffectProcessor CreateVideoEffect(IGraphicsDevicesAndContext devices)
        {
            return new BillboardEffectProcessor(this);
        }
    }
}