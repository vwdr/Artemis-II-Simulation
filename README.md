# Artemis II Simulation

This Unity simulation replays NASA’s Artemis II trajectory data to show which ground station can support the highest estimated data rate as Orion travels around the Moon.

## Run in Unity

Install Git, then install Unity **6000.0.24f1** through Unity Hub. With access to this private repository, run the following on macOS using the default Hub install location.

```sh
git clone https://github.com/vwdr/Artemis-II-Simulation.git
cd Artemis-II-Simulation
"/Applications/Unity/Hub/Editor/6000.0.24f1/Unity.app/Contents/MacOS/Unity" -projectPath "$PWD/unityproject"
```

On other platforms, clone the repository and open `unityproject/` in Unity Hub. Let Unity resolve the packages, then open `Assets/Scenes/Application.unity` and press **Play**. Drag the timeline to compare station availability and estimated rates at different points in the flight.

## Repository map

Paths are relative to `unityproject/`.

| Path | Purpose |
| --- | --- |
| `Assets/Scenes/Application.unity` | Main scene with the spacecraft, Earth, Moon, and station display. |
| `Assets/Data/` | NASA challenge CSVs with trajectory, station availability, and range data. |
| `Assets/Scripts/CSVReader.cs` | Loads the two datasets by column name. |
| `Assets/Scripts/DataInterpolater.cs` | Interpolates motion between samples and estimates data rates from station range and dish diameter. |
| `Assets/Scripts/Rocket.cs`, `Satellite.cs` | Rank available links and highlight the best one. |
| `Assets/Scripts/TimeKeeper.cs`, `FreeCam.cs` | Control mission time and camera movement. |
| `Assets/Models/`, `Assets/Prefabs/`, `Assets/Materials/` | Spacecraft components, antenna models, reusable objects, and surface materials. |
| `Packages/`, `ProjectSettings/` | Unity dependencies, editor version, and build configuration. |

## My contribution

I’m Ved Dwivedi. I worked with Aryan on the [JPS Astrohawks submission](https://github.com/def-SpaceWar/jps-nasa-astrohawks) for NASA’s App Development Challenge. I built spacecraft models and helped implement the link-budget calculation in `DataInterpolater.SetSatellite`. We coded together on Aryan’s laptop, so commits under his account include work we did together.

NASA supplied the mission data. We used Unity’s High Precision Framework for large-scale coordinates and its Universal Render Pipeline for rendering. I occasionally used ChatGPT for short code suggestions, much like autocomplete.
