using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;


namespace MemoryGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    //game textures
    private Texture2D _spaceBGSprite, _gameOverSprite;
    private List<Texture2D> _listOfCardSprites;

    //a list for our cards
    private List<Card> _listOfCards;

    //booleans
    private bool _mouseLeftClicked, _gameOver;

    //all the timers we need.
    private int _numCardsFlipped, _decisionTimer, _countDownTimer;
    
    //font for the timer
    private SpriteFont _timerFont;
    
    //music and sound
    private Song _gameMusic;
    private SoundEffect _cardFlipSound, _matchMadeSound, _gameOverHappySound, _gameOverSadSound; 

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        //change the default size of the window
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 768;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        //set up the lists
        _listOfCards = new List<Card>();
        _listOfCardSprites = new List<Texture2D>();

        //for tracking mouse clicks
        _mouseLeftClicked = false;

        //other variables that need to be set.
        _numCardsFlipped = 0;
        _decisionTimer = 0;
        _countDownTimer = 60 * 31;
        _gameOver = false;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        //prepare some of the graphics and fonts
        _spaceBGSprite = Content.Load<Texture2D>("Sprites/starryBackground");
        _gameOverSprite = Content.Load<Texture2D>("Sprites/gameOver");
        _timerFont = Content.Load<SpriteFont>("Fonts/TimerFont");

        //prepare the audio
        _gameMusic = Content.Load<Song>("Sounds/slimeSong");
        _cardFlipSound = Content.Load<SoundEffect>("Sounds/cardFlipSound");
        _matchMadeSound = Content.Load<SoundEffect>("Sounds/cashRegisterSound");
        _gameOverHappySound = Content.Load<SoundEffect>("Sounds/gameBonusSound"); 
        _gameOverSadSound = Content.Load<SoundEffect>("Sounds/gameOverSound"); 

        //play the music!
        if(MediaPlayer.State != MediaState.Stopped)
        {
            MediaPlayer.Stop();
        }

        MediaPlayer.Play(_gameMusic);


        //load the sprites into the list - each one is loaded twice to make the pairs.
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/asteroid"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/asteroid"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/coin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/coin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/console"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/console"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/crate"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/crate"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/gremlin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/gremlin"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/healthVial"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/healthVial"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/hero"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/hero"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/star"));
        _listOfCardSprites.Add(Content.Load<Texture2D>("Sprites/star"));

        //shuffle the list
        _listOfCardSprites = _listOfCardSprites.OrderBy(x => Random.Shared.Next()).ToList();


        //some screen coordinate math
        float startX = 100;
        float startY = 125;
        float xSpace = 125;
        float ySpace = 175;

        //no, go through the shuffled list and create cards that have the sprite pairs.
        for (int i = 0; i < _listOfCardSprites.Count; i++)
        {
            _listOfCards.Add(new Card(startX + (xSpace * (i % 4)), startY + (ySpace * (i / 4)), Content.Load<Texture2D>("Sprites/cardBack"), _listOfCardSprites[i], _cardFlipSound));
        }

    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();


        //while the game is running...
        if (!_gameOver)
        {
            //count down the timer
            _countDownTimer--;

            //assume no cards have been flipped yet.
            _numCardsFlipped = 0;
            
            //go through all the cards and see if any have actually been flipped.
            for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
            {
                if (_listOfCards[cardIndex].IsFlipped())
                    _numCardsFlipped++;

                if (_decisionTimer <= 0 && _numCardsFlipped >= 2)
                    _decisionTimer = 30;  //two cards were flipped, start the delay/decision timer
            }

            if (_decisionTimer > 0)  //we are in the decision code now - to match or not to match.
            {
                _decisionTimer--;    //count down the decision timer
                if (_decisionTimer == 0)
                {
                    //Step 1. Find the flipped cards
                    Card tempCard1 = null;
                    Card tempCard2 = null;
                    for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
                    {
                        if (_listOfCards[cardIndex].IsFlipped() && tempCard1 == null)
                            tempCard1 = _listOfCards[cardIndex];
                        else if (_listOfCards[cardIndex].IsFlipped() && tempCard2 == null)
                            tempCard2 = _listOfCards[cardIndex];
                    }
                    //Step 2. See if there is a match
                    if (tempCard1 != null && tempCard2 != null)
                    {
                        //Step 3. Remove matched cards.
                        if (tempCard1.GetCardType() == tempCard2.GetCardType())
                        {
                            _matchMadeSound.Play();
                            for(int j = _listOfCards.Count - 1; j >= 0; j--)
                            {
                                if (_listOfCards[j] == tempCard1)
                                {
                                    _listOfCards.RemoveAt(j);
                                }
                            }
                            for (int j = _listOfCards.Count - 1; j >= 0; j--)
                            {
                                if (_listOfCards[j] == tempCard2)
                                {
                                    _listOfCards.RemoveAt(j);
                                }
                            }
                        }
                        //Step 4. Flip unmatched cards back over
                        else
                        {
                            tempCard1.Flip();
                            tempCard2.Flip();
                        }
                    }
                }
            }


            //This code checks for mouse clicks from the user
            MouseState currentMouseState = Mouse.GetState();

            for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
            {
                //we successfully clicked on a card
                if (currentMouseState.LeftButton == ButtonState.Pressed
                    && !_mouseLeftClicked
                    && _listOfCards[cardIndex].GetBounds().Contains(currentMouseState.Position)
                    && _numCardsFlipped < 2)
                {
                    _mouseLeftClicked = true;
                    _listOfCards[cardIndex].Flip();
                }
            }

            //reset the mouse click tracker
            if (currentMouseState.LeftButton != ButtonState.Pressed)
            {
                _mouseLeftClicked = false;
            }

            //check for game over conditions
            if (_listOfCards.Count <= 0 || _countDownTimer <=0)
            {
                if (_countDownTimer > 0 && !_gameOver)
                    _gameOverHappySound.Play();
                if (_countDownTimer <= 0 && !_gameOver)
                    _gameOverSadSound.Play();
                
                _gameOver = true;
                
            }
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        _spriteBatch.Draw(_spaceBGSprite, new Vector2(0, 0), Color.White);

        //it's game ON - show the timer.
        if(!_gameOver)
            _spriteBatch.DrawString(_timerFont, "" + _countDownTimer / 60, new Vector2(900 - _timerFont.MeasureString("" + _countDownTimer / 60).X/2, 400 - _timerFont.MeasureString("" + _countDownTimer / 60).Y / 2), Color.White);

        //game over, show the game over image
        if (_gameOver)
        {
            _spriteBatch.Draw(_gameOverSprite, new Vector2(_graphics.PreferredBackBufferWidth / 2 -
                _gameOverSprite.Width / 2, _graphics.PreferredBackBufferHeight / 2 - _gameOverSprite.Height / 2), Color.White);
        }

        _spriteBatch.End();


        //it's GAME ON - show the cards.
        if (!_gameOver)
        {
            for (int cardIndex = 0; cardIndex < _listOfCards.Count; cardIndex++)
            {
                _listOfCards[cardIndex].Draw(_spriteBatch);
            }
        }

        base.Draw(gameTime);
    }
}
