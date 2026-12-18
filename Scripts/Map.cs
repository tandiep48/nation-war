using Godot;

namespace NationWar
{
	public partial class Map : Node2D
	{
		[Export] public Label SelectionLabel { get; set; }
		private Region? _selected;
		public override void _Ready()
		{
			foreach (Node child in GetChildren())
			{
				if (child is Region region)
				{
					region.Selected += OnRegionSelected;
				}
			}
		}
		private void OnRegionSelected(Region region)
		{
			if (_selected == region) return;
			if(_selected != null)
			{
				_selected.SetSelected(false);
			}
			_selected = region;
			region.SetSelected(true);
			SelectionLabel.Text = region.RegionName;
		}
	}
}
