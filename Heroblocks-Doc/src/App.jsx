import { Deck, Markdown, Slide, Stack } from "@revealjs/react";
import "reveal.js/reveal.css";
import "reveal.js/theme/blood.css";
import RevealHighlight from "reveal.js/plugin/highlight";

function App() {
  return (
    <Deck plugins={[RevealHighlight]}>
      <Markdown>
        {`
          ## Heroblock Documentation
        `}
      </Markdown>
      <Slide>
        <h5>Index</h5>
        <ol>
          <a href="#/Overview">
            <li>Overview</li>
          </a>
          <a href="#/Game">
            <li>Game Settings</li>
          </a>
          <a href="#/Level">
            <li>Level Logic</li>
          </a>
          <a href="#/Switch">
            <li>Switch and Condition System</li>
          </a>
          <a href="#/Inventory">
            <li>Items and Inventory</li>
          </a>
          <a href="#/Behaviours">
            <li>Behaviours</li>
          </a>
          <a href="#/Action">
            <li>Action System</li>
          </a>
          <a href="#/Dialogue">
            <li>Dialogue System</li>
          </a>
          <a href="#/Folders">
            <li>Folder Structure</li>
          </a>
          <a href="#/Prefabs">
            <li>Prefabs</li>
          </a>
          <a href="#/Guides">
            <li>Guides</li>
          </a>
        </ol>
      </Slide>

      <Stack>
        <Slide id="Overview">
          <h3> Overview </h3>
          <img src="/Intro/HeroBlocks Dialogue Notes.png" />
        </Slide>
        <Slide>
          <h3> Scene View </h3>
          <p>
            Unity's view where you can:
            <ul>
              <li>Preview the level</li>
              <li>Select Objects</li>
              <li>Edit Objects (Move, Scale, Delete, etc.)</li>
              <li>Add prefab to the scene</li>
            </ul>
          </p>
        </Slide>
        <Slide>
          <h3> Project View </h3>
          <p>
            Unity's view where you can browse the project files. You can find
            more info in the <a href="#/Folders">Folder Structure</a> section
          </p>
        </Slide>
        <Slide>
          <h3> Hierarchy View </h3>
          <p>
            Unity's view where you can see all the gameObjects currently present
            in the scene.
          </p>
        </Slide>
        <Slide>
          <h3> Inspector View </h3>
          <p>
            Unity's view where you can you can see all the infos and parameters
            of a selected gameObject.
          </p>
          <p>
            You can also see all the component attached to a gameObject and
            change their values.
          </p>
        </Slide>
        <Slide>
          <h3> Hero Block Wizard View </h3>
          <p>
            A custom view made exclusively for Hero Blocks. <br /> There are two
            tabs:
            <ul>
              <li>
                <strong>Level</strong> - From here you can see all the data of
                the <a href="#/Level">Level Logic</a>. Everything here is
                relative to the current scene.
              </li>
              <li>
                <strong>Game</strong> - From here you can tweek the{" "}
                <a href="#/Game">Game Settings</a>. Everything here is relative
                to the overall game.
              </li>
            </ul>
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Game">
          <h3>Game Settings</h3>
          <p>The game shares these infos between all the scenes</p>
          <ul>
            <li>
              <strong>Game Settings</strong> (Ignore this. It's needed for
              everything to work.)
            </li>
            <li>
              <strong>Game Switches</strong>
            </li>
            <li>
              <strong>Levels</strong>
            </li>
          </ul>
        </Slide>
        <Slide>
          <h3>Game Settings</h3>
          <h5>Game Switches</h5>
          <p>
            The <a href="#/Switch">switches</a> initialized when the player
            first starts the game.
          </p>
        </Slide>
        <Slide>
          <h3>Game Settings</h3>
          <h5>Levels</h5>
          <p>
            The list of the levels of the game. Those are played in order and
            when you add a new scene in the list the game updates all the infos
            automatically.
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Level">
          <h3>Level Logic</h3>
          <p>
            Contains a per-level logic and is refreshed when opening a new
            scene: it has:
          </p>
          <ul>
            <li>
              <strong>Description</strong>
            </li>
            <li>
              <strong>End Condition</strong>
            </li>
            <li>
              <strong>Level Switches</strong>
            </li>
            <li>
              <strong>Starting Inventory</strong>
            </li>
          </ul>
        </Slide>
        <Slide>
          <h3>Level Logic</h3>
          <h5>Description</h5>
          <p>
            This is what is shown to the player at the start of the level right
            after the level name. It is better to write any objective or hint.
          </p>
        </Slide>
        <Slide>
          <h3>Level Logic</h3>
          <h5>End Condition</h5>
          <p>
            It is a particular Condition (see{" "}
            <a href="#/Switch">Switch and Condition</a>). When it is fullfilled
            the level ends and the player can go to the next one (see{" "}
            <a href="#/Game">Game Settings</a>)
          </p>
        </Slide>

        <Slide>
          <h3>Level Logic</h3>
          <h5>Level Switches</h5>
          <p>
            These <a href="#/Switch">Switches</a> are initialized when the level
            starts and are shown in the end screen when the level ends.
          </p>
        </Slide>

        <Slide>
          <h3>Level Logic</h3>
          <h5>Starting Inventory</h5>
          <p>
            Here you can chose what items the player owns at the start of the
            level.
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Behaviours">
          <h3>Behaviours</h3>
          <p>
            You can attach many sort of different behaviours to a selected
            gameObject. Like:
          </p>
          <ul>
            <li>
              <strong>Health</strong>
            </li>
            <li>
              <strong>Damager</strong>
            </li>
            <li>
              <strong>Interactable</strong>
            </li>
            <li>
              <strong>Dialogue Speaker Npc</strong>
            </li>
            <li>
              <strong>Triggers</strong>
            </li>
            <li>
              <strong>AI</strong>
            </li>
          </ul>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <p>You can find the behaviours for Hero Blocks here:</p>
          <div className="col2">
            <img src="/Behaviour/Behav1.png" />
            <img src="/Behaviour/Behav2.png" />
          </div>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <h5>Health</h5>
          <p>
            An element with an <strong>Health</strong> component may be damaged
            and when their health goes to 0 the element is removed from the
            scene. Click <a href="#/Guide_Health">here</a> to see how to set up
            an Health component.
          </p>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <h5>Damager</h5>
          <p>
            This component is applied to a gameObject with a HitBox Collider
            (click <a href="#/Guide_Damager">here</a> to learn how to setup).
            Once the object collides with an element with the{" "}
            <strong>Health</strong> component it will inflict damage.
          </p>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <h5>Interactable</h5>
          <p>
            This component allows the user to interact with an element in the
            scene. It uses advanced Unity features. If you don't know how
            Unity's Events work you can ignore this component and utilize the
            other components or prefabs.
          </p>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <h5>Dialogue Speaker Npc</h5>
          <p>
            When the player interacts with an element with this component a new{" "}
            <a href="#/Dialogues">Dialogue</a> is shown
          </p>
          <p>
            If you don't want to setup a new component for it you can find a
            ready to use <a href="#/Prefabs">prefab</a>
          </p>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <h5>Triggers</h5>
          <p>With the triggers you can have a more complex scene:</p>
          <ul>
            <li>
              <strong>Action Trigger</strong> A component that triggers an{" "}
              <a href="#/Action">Action</a> must be called by code.
            </li>
            <li>
              <strong>Collider Trigger</strong> Execute an{" "}
              <strong>Action Trigger</strong> when a collision happens.
            </li>
            <li>
              <strong>Conditional Trigger</strong> Choses which{" "}
              <strong>Action Trigger</strong> to execute when a collision
              happens using a <a href="#/Switch">Condition</a>.
            </li>
          </ul>
        </Slide>
        <Slide>
          <h3>Behaviours</h3>
          <h5>AI</h5>
          <p>
            From here you can find the components that enables AI behaviours
            like: movement for AIBrain and Shooting capabilities for AIShooter.
          </p>
          <p>
            Follow <a href="#/Guide_Walkable"> this guide </a> to know how to
            setup the walkable paths for the AIBrain.
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Inventory">
          <h3>Items and Inventory</h3>
          <p>
            Hero blocks provides a simple but powerful inventory system, you can
            collect items and ability, some of them may be equipped but only one
            at a time.
          </p>
        </Slide>
        <Slide id="Inventory">
          <h3>Item Data</h3>
          <p>
            You can create a new item in the <a href="#/Folders">Data</a> folder
            like this:
          </p>
          <img src="/Inventory/NewItem.png" />
        </Slide>
        <Slide id="Inventory">
          <h3>Item Data</h3>
          <h5>Stackable</h5>
          <p>
            If an Item is marked as stackable for the inventory becomes
            important how many items of that type you have. If it isn't the game
            always treats the item as one.
          </p>
        </Slide>
        <Slide id="Inventory">
          <h3>Item Data</h3>
          <h5>Persistence</h5>
          <p>
            Once the level is completed all the items marked as
            <strong> Persistent </strong> are saved, They can be recovedered in
            the next level is the player finds a <strong> Chest</strong>.
          </p>
          <p>
            The Chest can be found as a <a href="#/Prefabs"> Prefab </a>
          </p>
        </Slide>
        <Slide id="Inventory">
          <h3>Items</h3>
          <p>There are different types of Items:</p>
          <ul>
            <li>
              <strong>Generic</strong> - This has no logic but can be collected
              and checked by <a href="Switch">Conditions</a>
            </li>
            <li>
              <strong>Invincibility</strong> - When Equipped can be triggered
              with Q and the player cannot be damaged for a limited time.
            </li>
            <li>
              <strong>Action</strong> - When Equipped can be triggered with Q
              and execute an <a href="#/Action">Action</a>.
            </li>
          </ul>
        </Slide>
        <Slide id="Inventory">
          <h3>Abilties</h3>
          <p>And different types of Abilities:</p>
          <ul>
            <li>
              <strong>Sprint</strong> - When equipped can increase the player
              speed while pressing SHIFT.
            </li>
            <li>
              <strong>Shoot</strong> - Only for the FPS Character, grants
              shooting ability with the left button on the mouse.
            </li>
            <li>
              <strong>Fireball</strong> - When equipped can shoot fireball
              pressing Q.
            </li>
            <li>
              <strong>Jump</strong> - Doesn't need to be equipped, the player
              can press SPACE to jump.
            </li>
          </ul>
        </Slide>
        <Slide id="Inventory">
          <h3>Item Data</h3>
          <p>
            Items can be obtained by a Pickable Item (see{" "}
            <a href="#/Prefabs">Prefabs</a>) or with an{" "}
            <a href="#/Action">Action</a>
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Switch">
          <h3>Switch and Condition</h3>
          <p>
            In order to have complex game capabilities Hero Blocks needs to
            store some informations, such like: numer of points, amount of coins
            enemies defeated, and many others... Some can be stored as
            <a href="#/Inventory"> Items in the inventory </a> but in many case
            we don't want to show those informations in an inventory.
          </p>
        </Slide>
        <Slide>
          <h3>Switch and Condition</h3>
          <h5>Switch</h5>
          <p>
            For this reason the switches were implemented: think of them like a
            light switch that you can change and check at any time. They come in
            two types: Boolean and Counter. Booleans are only On and Off,
            Counters on the other hand is an integer number that can keep track
            of increasing numbers.
          </p>
        </Slide>
        <Slide>
          <h3>Switch and Condition</h3>
          <h5>Condition</h5>
          <p>
            Conditions are special structures that when checked return true or
            false. Each condition serves a different purpose and are used to
            check values throghout the project. See{" "}
            <a href="Dialogue">Dialogue System</a>,{" "}
            <a href="Level">Level Logic</a> and{" "}
            <a href="Behaviours">Conditional Trigger</a>
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Action">
          <h3>Action System</h3>
          <p>
            An action is an event that changes something in the game, there are
            several types of actions:
          </p>
          <ul>
            <li>
              <strong>Switch</strong>
            </li>
            <li>
              <strong>Add/Remove Item</strong>
            </li>
            <li>
              <strong>Heal/Damage</strong>
            </li>
            <li>
              <strong>Toggle/Turn On/Turn Off GameObject</strong>
            </li>
            <li>
              <strong>Win/Lose</strong>
            </li>
          </ul>
        </Slide>
        <Slide>
          <h3>Action System</h3>
          <h5>Switch</h5>
          <p>
            With this action you can change the value of a{" "}
            <a href="#/Switch">Switch</a> to a new one, wheter it is completely
            new or relative to its current value
          </p>
        </Slide>
        <Slide>
          <h3>Action System</h3>
          <h5>Add/Remove Item</h5>
          <p>
            With this actions you can add and remove items in and out the
            inventory.
          </p>
        </Slide>
        <Slide>
          <h3>Action System</h3>
          <h5>Heal/Damage</h5>
          <p>
            You can damage or heal the player for an amount of points. (See{" "}
            <a href="#/Behaviours"> here </a> for info)
          </p>
        </Slide>
        <Slide>
          <h3>Action System</h3>
          <h5>Toggle/Turn On/Turn Off GameObject</h5>
          <p>Changes the state of a GameObject in the scene.</p>
          <p>
            <strong> IMPORTANT: </strong> do not use this action on a{" "}
            <a href="#/Inventory"> Action Item</a>. An ItemData should not have
            any scene reference.
          </p>
        </Slide>
        <Slide>
          <h3>Action System</h3>
          <h5>Win/Lose</h5>
          <p>Immediately win or lose the level.</p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Dialogue">
          <h3>Dialogue System</h3>
          <p>
            Hero Blocks has a powerful system that enables you to write
            non-linear dialogues.
          </p>
          <p>
            Each Dialogue is composed of a list of{" "}
            <strong>Dialogue Blocks</strong>.
          </p>
          <p>
            Each Speaker has a default Dialogue and an undefined number of
            optional dialogues, each optional dialogue has also an identifier.
          </p>
        </Slide>
        <Slide id="Dialogue">
          <h3>Dialogue System</h3>
          <h5>Dialogue Blocks</h5>
          <p>There are 3 kinds of Dialogue Blocks:</p>
          <ul>
            <li>
              <strong>Line</strong>
            </li>
            <li>
              <strong>Condition</strong>
            </li>
            <li>
              <strong>Action</strong>
            </li>
          </ul>
        </Slide>
        <Slide>
          <h3>Dialogue System</h3>
          <h5>Dialogue Block - Line</h5>
          <p>This Dialogue Blocks shows a dialogue line and the actor.</p>
          <p>
            For example an actor could be "Erica" and the message "I can't find
            my cat, find it for me, please!"
          </p>
        </Slide>
        <Slide>
          <h3>Dialogue System</h3>
          <h5>Dialogue Block - Line Answers</h5>
          <div className="col2">
            <img src="/Dialogue/Answers.png" />
            <p>
              <p>
                A Line can also have several answers. Each of those answer can
                change the continuation to an optional dialogue by checking the
                flag and specifying its id
              </p>
            </p>
          </div>
        </Slide>
        <Slide>
          <h3>Dialogue System</h3>
          <h5>Dialogue Block - Condition</h5>
          <p>
            This Dialogue Blocks checks a <a href="#/Switch"> Condition </a> and
            then if the checkbox of the value is checked goes to the optonal
            dialogue
          </p>
        </Slide>
        <Slide>
          <h3>Dialogue System</h3>
          <h5>Dialogue Block - Action</h5>
          <p>
            This Dialogue Block Execute an <a href="#/Action"> Action </a> and
            nothing else. No message is shown.
          </p>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Folders">
          <h3>Folder Structure</h3>
          <p>The most important folders are:</p>
          <ul>
            <li>Art</li>
            <li>Data</li>
            <li>Prefabs</li>
            <li>Scenes</li>
          </ul>
          <p>
            You can ignore the other folders, those are needed for Hero Blocks
            to work correctly.
          </p>
        </Slide>
        <Slide>
          <h3>Folder Structure</h3>
          <h4>/Art</h4>
          Here you can find 3d assets, images and audio files.
        </Slide>
        <Slide>
          <h3>Folder Structure</h3>
          <h4>/Data</h4>
          Here you can find 3d assets, images and audio files.
        </Slide>
        <Slide>
          <h3>Folder Structure</h3>
          <h4>/Prefab</h4> Premade gameObjects, see{" "}
          <a href="#/Prefabs">Prefabs</a> for the full list..
        </Slide>
        <Slide>
          <h3>Folder Structure</h3>
          <h4>/Scenes</h4>
          All the scenes you created (in the "-" folder there are also the
          template scene, don't change anything in this folder).
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Prefabs">
          <h3>Prefabs</h3>
          <p>
            Prefabs are ready-to-use object that you can drag and drop in your
            scene. They are divided by game genre.
          </p>
        </Slide>
        <Slide id="Prefabs">
          <h3>Prefabs</h3>
          <h5>Characters</h5>
          <p>
            Is required at least one playable character per scene, it should be
            included in your scene if you followed
            <a href="#/Guide_Scene"> the guide </a>
          </p>
          <p> You can find a character under Platform, Racing and Shooting</p>
        </Slide>
        <Slide>
          <h3>Prefabs</h3>
          <h5>Song Player</h5>
          <p>Plays a song in loop. You can only have one per scene.</p>
        </Slide>
        <Slide>
          <h3>Prefabs</h3>
          <h5>Pickable Item</h5>
          <p>
            When the player collides with this object they get the item assigned
            in the inspector. When an Item is assigned it automatically updates
            its image.
          </p>
        </Slide>
        <Slide>
          <h3>Prefabs</h3>
          <h5>Portal</h5>
          <p>
            This interactable teleports to the position of another portal (must
            be assigned in the inspector). You can also edit the spawn position
            (shown by the red sphere).
          </p>
        </Slide>
        <Slide>
          <h3>Prefabs</h3>
          <h5>Previous Item Chest</h5>
          <p>
            This interactable adds to the inventory the persistent items of the
            previous level.
          </p>
        </Slide>
        <Slide>
          <h3>Prefabs</h3>
          <h5>Sign</h5>
          <p>
            A simple "speaker npc", with everything you need to make a
            interactable sign the player can read.
          </p>
        </Slide>
      </Stack>

      <Slide id="Guides">
        <h3>Guides</h3>
        <ol>
          <a href="#/Guide_Scene">
            <li>How to create a new Scene</li>
          </a>
          <a href="#/Guide_Ground">
            <li>How to create ground and obstacles</li>
          </a>
          <a href="#/Guide_Health">
            <li>How to setup an object with Health</li>
          </a>
          <a href="#/Guide_Damage">
            <li>How to setup a Damager</li>
          </a>
          <a href="#/Guide_Walkable">
            <li>How to update the walkable area</li>
          </a>
        </ol>
      </Slide>

      <Stack>
        <Slide id="Guide_Scene">
          <h3>How to create a new Scene</h3>
          <div className="col2">
            <img src="/Guide/Scene1.png" />
            <p>You can easily create a new scene from this tab.</p>
          </div>
        </Slide>
        <Slide id="Guide_Scene">
          <h3>How to create a new Scene</h3>
          <div className="col2">
            <img src="/Guide/Scene2.png" />
            <p>You can choose between a simple template or a blank project.</p>
          </div>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Guide_Ground">
          <h3>How to create ground and obstacles</h3>
          <div className="col2">
            <img src="/Guide/Collision1.png" />
            <img src="/Guide/Collision2.png" />
          </div>
        </Slide>

        <Slide id="Guide_Ground">
          <h3>How to create ground and obstacles</h3>
          <div className="col2">
            <img src="/Guide/Collision3.png" />
            <p>
              IsTrigger should be set as false, otherwise it's no more an
              obstacle.
            </p>
          </div>
        </Slide>

        <Slide>
          <h3>How to create ground and obstacles</h3>

          <div className="col2">
            <img src="/Guide/Collision4.png" />
            <p>
              <strong> REMEMBER: </strong> Only objects in Default and Character
              Layer are considered when checking collisions. Use Character for
              every character you want to move, use Default otherwise.
            </p>
          </div>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Guide_Health">
          <h3>How to setup an object with Health</h3>
          <div className="col2">
            <img src="/Guide/Health1.png" />
            <div>
              <p>
                Add a rigidbody to your gameObject. (If it doesn't have one)
              </p>
              <p>
                If it has a CharacterController create a child gameObject and
                add a rigidbody to it (like step 3).
              </p>
            </div>
          </div>
        </Slide>
        <Slide>
          <h3>How to setup an object with Health</h3>
          <div className="col2">
            <img src="/Guide/Health2.png" />
            <p>Then add an Health component to tha object</p>
          </div>
        </Slide>
        <Slide>
          <h3>How to setup an object with Health</h3>
          <div className="col2">
            <img src="/Guide/Health3.png" />
            <p>Add a children gameObject to the object</p>
          </div>
        </Slide>
        <Slide>
          <h3>How to setup an object with Health</h3>
          <div className="col2">
            <img src="/Guide/Health4.png" />
            <ul>
              <li>Add a collider</li>
              <li>Set IsTrigger to true</li>
              <li>Set the tag to HitBox</li>
              <li>Edit the shape</li>
            </ul>
          </div>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Guide_Damage">
          <h3>How to setup a Damager</h3>
          <p>Just like Health but this differnces</p>
          <ul>
            <li>Use Damager insted of Health</li>
            <li>Use tag Hurtbox instead of HitBox</li>
          </ul>
        </Slide>
      </Stack>

      <Stack>
        <Slide id="Guide_Walkable">
          <h3>How to update the walkable area</h3>
          <div className="col2">
            <img src="/Guide/Walk.png" />
            <p>
              Update the walkable area by clicking this button from the Hero
              Block Wizard.
            </p>
          </div>
        </Slide>
        <Slide>
          <h3>How to update the walkable area</h3>
          <div className="col2">
            <img src="/Guide/Layer.png" />
            <p>
              <strong> REMEMBER: </strong> Objects in the Character Layer won't
              count towards the collision detection, only objects in the Default
              layer are both walkable and considered an obstacle.
            </p>
          </div>
        </Slide>
      </Stack>

      {/* <Slide background="#111827">
        <h2>Second slide</h2>
      </Slide>

      <Slide>
        <h2>Step by step</h2>
        <Fragment as="p">First point</Fragment>
        <Fragment as="p">Second point</Fragment>
        <Fragment asChild>
          <p>Third point</p>
        </Fragment>
      </Slide>
      <Slide>
        Before
        <Fragment as="p">Test</Fragment>
        <Fragment asChild>
          <h1>Test2</h1>
        </Fragment>
        <Fragment animation="fade-up">Fades up</Fragment>
        After
      </Slide>
      <Slide>
        <Fragment animation="highlight-red" index={2}>
          Highlighted last
        </Fragment>
      </Slide>

      <Stack>
        <Slide>Vertical 1</Slide>
        <Slide>Vertical 2</Slide>
      </Stack>

      <Slide id="test">
        <h1>Test</h1>
      </Slide> */}
    </Deck>
  );
}

export default App;
