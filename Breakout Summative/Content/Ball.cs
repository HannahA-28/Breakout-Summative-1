using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Breakout_Summative.Content
{
    public class Ball
    {
        private Rectangle _location;
        private Vector2 _speed;
        private Texture2D _texture;
        private Color _color;

        private Ball(Texture2D texture, Rectangle location, Vector2 speed, Color color)
        {
            _location = location;
            _texture = texture;
            _color = color;
            _speed = speed;
        }

        public void Draw(SpriteBatch spritebatch)
        {
            spritebatch.Draw(_texture, _location, _color);
        }

        public void Update(Rectangle window, Paddle paddle, List<Brick> bricks)
        {
            bool collisionX = false;
            bool collisionY = false;

            // Horizontal Collision
            _location.X += (int)_speed.X;

            if (_location.Right >= window.Width || _location.Left <= 0)
            {
                _location.X -= (int)_speed.X;
                _speed.X *= -1;
            }

            if (_location.IntersectsWith(paddle.Location))
            {
                if (_location.X <= paddle.X) // hits lefts
                {
                    _location = new Rectangle(paddle.X - _location.Width - 1, _location.Y, _location.Height, _location.Width);
                }
                else if (_location.X <= paddle.Right) // hits right
                {
                    _location = new Rectangle(paddle.Right, _location.Y, _location.Height, _location.Width);
                }
                if (!(paddle.Speed.X * _speed.X > 0))
                    _speed.X *= -1;

                for (int i = 0; i < bricks.Count; i++)
                {
                    if (_location.Intersect(bricks[i].Rect))
                    {
                        collisionX = true;
                        bricks.Remove(bricks[i]);
                        i--;
                    }
                }
                if (collisionX)
                {
                    _location.X -= (int)_speed.X;
                    _speed.X *= -1;
                    collisionX = false;
                }

                //vertical movement
                _location.Y += (int)_speed.Y;
                if (_location.Top <= 0)
                {
                    _location.Y -= (int)_speed.Y;
                    _speed.Y *= -1;
                }
                if (_location.Intersect(paddle.Location))
                {
                    _location.Y -= (int)_speed.Y;
                    _speed.Y *= -1;

                    //if the paddle and ball are moving in the same direction
                    if (paddle._speed.X * _speed.X > 0)
                    {
                        _speed.X *= 2;
                    }
                    else if (paddle._speed.X * _speed.X < 0)
                    {
                        _speed.X /= 2;
                    }
                    if (_speed.X > 0)
                        _speed.X = MathHelper.Clamp(_speed.X, 1f, 8f);
                    else if (_speed.X < 0)
                        _speed.X = MathHelper.Clamp(_speed.X, -8f, -1f);
                }

                for (int i = 0; i < bricks.Count; i++)
                {
                    if (_location.Intersects(bricks[i].Rect))
                    {
                        collisionY = true;
                        bricks.Remove(bricks[i]);
                        i--;
                    }
                }
                if(collisionY == true)
                {
                    _location.Y -= (int)_speed.Y;
                    _speed.Y *= -1;
                    collisionY = false;
                }
                public Rectangle Location
                {
                    get { return _location; }
                    set { _location = value; }
                }
                public Vector2 Speed
                {
                    get { return _speed; }
                    set { _speed = value; }
                }

            }
        }
    }
}
