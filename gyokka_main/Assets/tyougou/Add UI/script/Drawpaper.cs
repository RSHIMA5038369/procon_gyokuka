using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drawpaper: MonoBehaviour
{
	Texture2D drawTexture;
	Color[] buffer;

	public bool drow_ray = true;
	public float maxDistance = 30;
	[System.NonSerialized] public float distance;
	[SerializeField] private GameObject rayobj;

	void Start()
	{
		Texture2D mainTexture = (Texture2D)GetComponent<Renderer>().material.mainTexture;
		Color[] pixels = mainTexture.GetPixels();

		buffer = new Color[pixels.Length];
		pixels.CopyTo(buffer, 0);

		drawTexture = new Texture2D(mainTexture.width, mainTexture.height, TextureFormat.RGBA32, false);
		drawTexture.filterMode = FilterMode.Point;
	}

	public void Draw(Vector2 p)
	{
		for (int x = 0; x < 256; x++)
		{
			for (int y = 0; y < 256; y++)
			{
				if ((p - new Vector2(x, y)).magnitude < 3)
				{
					buffer.SetValue(Color.black, x + 256 * y);
				}
			}
		}
	}

	void Update()
	{
		/*
        if (Input.GetMouseButton(0))
        {

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100.0f))
            {
                Draw(hit.textureCoord * 256);
            }

            drawTexture.SetPixels(buffer);
            drawTexture.Apply();
            GetComponent<Renderer>().material.mainTexture = drawTexture;
        }
		*/
		Vector3 fwd = rayobj.transform.TransformDirection(-Vector3.up);
		RaycastHit hit;
		if (Physics.Raycast(rayobj.transform.position, fwd, out hit, maxDistance))
		{
			Draw(hit.textureCoord * 256);
		}

		drawTexture.SetPixels(buffer);
		drawTexture.Apply();
		GetComponent<Renderer>().material.mainTexture = drawTexture;

		if (drow_ray)
		{
			Debug.DrawRay(rayobj.transform.position, fwd * maxDistance, Color.red, 0, false);
		}

	}
}
