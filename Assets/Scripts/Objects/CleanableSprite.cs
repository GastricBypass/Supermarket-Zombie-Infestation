using UnityEngine;

public class CleanableSprite : MonoBehaviour
{
    [SerializeField]
    private SpriteMask _mask;
    [SerializeField]
    private SpriteRenderer _sourceSprite;

    private Color[] _colors;
    private int _width;
    private int _height;

    private void Start()
    {
        if (_mask == null)
        {
            _mask = GetComponent<SpriteMask>();
        }

        if (_sourceSprite == null)
        {
            _sourceSprite = GetComponent<SpriteRenderer>();
        }

        var sprite = _sourceSprite.sprite;

        //_mask.sprite.texture.Reinitialize(sourceSprite.texture.width, sourceSprite.texture.height);
        //_mask.sprite.texture.Apply();

        //var newTexture = new Texture2D(sourceSprite.texture.width, sourceSprite.texture.height);
        //Graphics.CopyTexture(_mask.sprite.texture, newTexture);

        var newTexture = new Texture2D(sprite.texture.width, sprite.texture.height, TextureFormat.RGBA32, false);
        newTexture.alphaIsTransparency = true;
        newTexture.wrapMode = TextureWrapMode.Clamp;
        newTexture.ignoreMipmapLimit = false;

        newTexture.name = "generated mask texture";
        newTexture.Apply();

        // doesn't seem to actually change _mask.sprite.texture
        //Graphics.CopyTexture(newTexture, _mask.sprite.texture);

        // this is actually working as it's set up in Start, but for some reason it doesn't make the mask work as the texture changes
        var pivot = new Vector2(0.5f, 0.5f);
        var sizeX = _sourceSprite.size.x * sprite.pixelsPerUnit;
        var sizeY = _sourceSprite.size.y * sprite.pixelsPerUnit;
        var rect = new Rect(Vector2.zero, new Vector2(sizeX, sizeY));
        _mask.sprite = Sprite.Create(newTexture, rect, pivot, sprite.pixelsPerUnit);
        _colors = _mask.sprite.texture.GetPixels();
        _width = _mask.sprite.texture.width;
        _height = _mask.sprite.texture.height;

        ClearMask();
    }

    private void ClearMask()
    {
        for (int i = 0; i < _colors.Length; ++i)
        {
            // TODO: Maybe more efficient to make a new array depending on how the colors are initialized;
            _colors[i] = Color.white;
        }

        _mask.sprite.texture.SetPixels(_colors);
        _mask.sprite.texture.Apply();
    }

    public void DrawOnMask(int cx, int cy, int r)
    {
        int px, nx, py, ny, d;

        for (int x = 0; x <= r; x++)
        {
            d = (int)Mathf.Ceil(Mathf.Sqrt(r * r - x * x));

            for (int y = 0; y <= d; y++)
            {
                px = cx + x;
                nx = cx - x;
                py = cy + y;
                ny = cy - y;

                _colors[py * _width + px] = Color.white;
                _colors[py * _width + nx] = Color.white;
                _colors[ny * _height + px] = Color.white;
                _colors[ny * _height + nx] = Color.white;
            }
        }

        _mask.sprite.texture.SetPixels(_colors);
        _mask.sprite.texture.Apply(false);
    }

    public void SetAreaClean(Vector2 centerPosition, Vector2 areaSize, float angle, bool clean = true)
    {
        //for (int x = 0; x < _width; x++)
        //{
        //    for (int y = 0; y < _height; y++)
        //    {

        //    }
        //}

        for (int i = 0; i < _colors.Length; ++i)
        {
            // TODO: Maybe more efficient to make a new array depending on how the colors are initialized;
            _colors[i] = _colors[i] == Color.white ? Color.clear : Color.white;
        }

        _mask.sprite.texture.SetPixels(_colors);
        _mask.sprite.texture.Apply(); // TODO: it seems to be setting right but it's not actually making the update
    }

    // TODO: Needlessly explicit, delete
    public void SetAreaDirty(Vector2 centerPosition, Vector2 areaSize, float angle, bool dirty = true)
    {
        SetAreaClean(centerPosition, areaSize, angle, !dirty);
    }
}
