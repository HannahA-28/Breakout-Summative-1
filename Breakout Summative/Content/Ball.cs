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
            }
        }
    }
}
