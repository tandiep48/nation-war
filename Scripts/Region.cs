using Godot;

namespace NationWar
{
	public partial class Region : Area2D
	{
		private static readonly Color HoveredColor = Colors.Yellow;
		private static readonly Color SelectedColor = Colors.Green;
		[Signal]
		public delegate void SelectedEventHandler(Region region);

		[Export]
		public string RegionName { get; set; }
		private bool _isSelected, _isHovered;
		private Color _originalColor;
		private Polygon2D _polygon;
		public override void _Ready()
		{
			_polygon = GetNode<Polygon2D>("Polygon2D");
			_originalColor = _polygon.Color;
			MouseEntered += OnMouseEntered;
			MouseExited += OnMouseExited;
			InputEvent += OnInputEvent;
		}

		public void SetSelected(bool value)
		{
			_isSelected = value;
			UpdateColor();
		}

		private void OnMouseEntered()
		{
			_isHovered = true;
			UpdateColor();
		}

		private void OnMouseExited()
		{
			_isHovered = false;
			UpdateColor();
		}

		private void UpdateColor()
		{
			if (_isSelected)
			{
				_polygon.Color = SelectedColor;
			}
			else if (_isHovered)
			{
				_polygon.Color = HoveredColor;
			}
			else
			{
				_polygon.Color = _originalColor;
			}
		}

		private void OnInputEvent(Node viewport, InputEvent @event, long shapeIdx)
		{
			if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
			{
				EmitSignal(SignalName.Selected, this);
			}
		}

	}
}