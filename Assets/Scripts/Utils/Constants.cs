using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

public static class Constants
{
	public const string HIGHLIGHT_SHADER_PATH = "Assets/ShaderGraph/MatHighlightUnit.mat";
	public const int PROPS_SORT_ORDER = 1;
	public const float DEFAULT_ANIMATION_SPEED = 4f;
}

public static class SortingLayerHelper {
	
	private static readonly Dictionary<SortingLayerEnum,int> LayerCache = 
		Enum.GetValues(typeof(SortingLayerEnum)).Cast<SortingLayerEnum>()
		.ToDictionary(e => e, e => SortingLayer.NameToID(e.ToString()));
		
	public static int GetLayer(SortingLayerEnum value) {
		return LayerCache[value];
	}
	
	public static void SetRendererLayer(Renderer renderer, SortingLayerEnum value) {
		var layer = SortingLayer.GetLayerValueFromID(LayerCache[value]);
		renderer.sortingLayerID = layer;
	}
}

public enum SortingLayerEnum {
	DEFAULT,
	FLOOR,
	GROUND_HIGHLIGHT,
	DEBUG_HIGHLIGHT,
	PROPS
}
