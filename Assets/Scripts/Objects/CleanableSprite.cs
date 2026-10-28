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


        // Initialize new sprite based on the attached sprite renger for the mask to use.
        // The CleanableSprite process will make edits to the sprite, we don't want to alter the original.
        var sprite = _sourceSprite.sprite;

        var newTexture = new Texture2D(sprite.texture.width, sprite.texture.height, TextureFormat.RGBA32, false);
        
        var pivot = new Vector2(0.5f, 0.5f);
        var sizeX = _sourceSprite.size.x * sprite.pixelsPerUnit;
        var sizeY = _sourceSprite.size.y * sprite.pixelsPerUnit;
        var rect = new Rect(Vector2.zero, new Vector2(sizeX, sizeY));
        _mask.sprite = Sprite.Create(newTexture, rect, pivot, sprite.pixelsPerUnit);

        _colors = _mask.sprite.texture.GetPixels();
        _width = _mask.sprite.texture.width;
        _height = _mask.sprite.texture.height;

        ClearMask(); // required initial step for new texture
    }

    private void ClearMask()
    {
        for (int i = 0; i < _colors.Length; ++i)
        {
            // TODO: Maybe more efficient to make a new array depending on how the colors are initialized;
            _colors[i] = Color.clear;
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
        // TODO: This is very inefficient, noticing significant slowdown when cleaning and profiler catches it
        // Can we do better than setting every pixel of the sprite?
        // Is it even better to do that much less? Bigger areas will still slow things down.
        // Maybe something to do with setting an approximate area?

        // TODO: This is not working when the size of the sprite is anything but its normal pixel size. 
        // We either need to commit to exactly consistent sizes for cleanable items or I need to figure this out.
        var radians = -angle * Mathf.Deg2Rad;
        var cos = Mathf.Cos(radians);
        var sin = Mathf.Sin(radians);
        var areaMin = new Vector2(-areaSize.x / 2, -areaSize.y / 2);
        var areaMax = new Vector2(areaSize.x / 2, areaSize.y / 2);

        var xScale = _sourceSprite.size.x / (_width / _sourceSprite.sprite.pixelsPerUnit);
        var yScale = _sourceSprite.size.y / (_height / _sourceSprite.sprite.pixelsPerUnit);

        for (int y = 0; y < _height; y++)
        {
            for (int x = 0; x < _width; x++)
            {
                var xPoint = ((x / (float)_width) * _sourceSprite.size.x) / xScale - (_sourceSprite.size.x / 2);
                var yPoint = ((y / (float)_height) * _sourceSprite.size.y) / yScale - (_sourceSprite.size.y / 2);

                var worldPoint = new Vector2(xPoint, yPoint) + (Vector2)transform.position;

                // check local space of the area
                var positionToArea = worldPoint - centerPosition;
                var localX = positionToArea.x * cos - positionToArea.y * sin;
                var localY = positionToArea.x * sin + positionToArea.y * cos;

                if (localX >= areaMin.x && localX <= areaMax.x &&
                    localY >= areaMin.y && localY <= areaMax.y)
                {
                    var colorIndex = y * _width + x;
                    _colors[colorIndex] = clean ? Color.white : Color.clear;
                }
            }
        }

        _mask.sprite.texture.SetPixels(_colors);
        _mask.sprite.texture.Apply();
    }
}
