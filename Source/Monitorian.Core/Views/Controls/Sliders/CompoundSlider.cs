using System.Windows;

namespace Monitorian.Core.Views.Controls
{
	public class CompoundSlider : ShadowSlider
	{
		public bool IsUnison
		{
			get => (bool)GetValue(IsUnisonProperty);
			set => SetValue(IsUnisonProperty, value);
		}

		public static readonly DependencyProperty IsUnisonProperty =
			DependencyProperty.Register(nameof(IsUnison), typeof(bool), typeof(CompoundSlider), new PropertyMetadata(false));
	}
}
