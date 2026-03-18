# HKRLEnv

[![Project Page](https://img.shields.io/badge/Project-Page-2ea44f)](https://oc-storm.weipuzhang.com/)
[![Conference](https://img.shields.io/badge/ICLR-2026-blue)](https://openreview.net/forum?id=qmEyJadwHA)
[![Paper](https://img.shields.io/badge/Paper-ArXiv-B31B1B.svg)](https://arxiv.org/pdf/2501.16443)
[![Code](https://img.shields.io/badge/GitHub-Code-181717?logo=github)](https://github.com/weipu-zhang/OC-STORM)
[![YouTube](https://img.shields.io/badge/YouTube-Video-FF0000?logo=youtube&logoColor=white)](https://www.youtube.com/watch?v=lGQLdTBY4_Q)
[![Bilibili](https://img.shields.io/badge/Bilibili-Video-00A1D6?logo=bilibili&logoColor=white)](https://www.bilibili.com/video/BV123HyzuEJy)

HKRLEnv is a Hollow Knight mod designed to provide a Reinforcement Learning (RL) environment. It serves as the game-side interface for the [**OC-STORM**](https://oc-storm.weipuzhang.com/) framework, enabling sample-efficient RL training through real-time game state extraction.



OC-STORM Paper: Object-Centric World Models from Few-Shot Annotations for Sample-Efficient Reinforcement Learning. ICLR 2026. Weipu Zhang, Adam Jelley, Trevor McInroe, Amos Storkey, Gang Wang

## Features

- **Real-time State Logging**: High-frequency logging of game events to a dedicated file (`custom_log.log`) in the persistent data path.
- **Player Status Tracking**: Hooks into `AfterTakeDamageHook` and `BeforeAddHealthHook` to monitor player HP changes.
- **Enemy HP Monitoring**: Automatically attaches an `HPTracker` component to spawned enemies (via `OnEnableEnemyHook`) to track health changes per frame.
- **Scene Context**: Logs scene transitions to provide spatial context for RL agents (e.g., identifying boss arenas).

## Implementation Details

The mod utilizes the Hollow Knight Modding API to intercept game events:

- `HKRLEnv.cs`: Main mod entry point, manages hooks and scene change events.
- `HPTracker.cs`: MonoBehaviour component that monitors `HealthManager` state on enemy GameObjects.
- `CustomFileLogger.cs`: Handles asynchronous-like file I/O to minimize impact on game frame rates while providing data to the RL agent.

## Usage

This mod is intended to be used in conjunction with the [OC-STORM](https://github.com/weipu-zhang/OC-STORM) repository. It is provided for people interested in the environment's implementation. For reproducing OC-STORM results, it is recommended to use the pre-compiled binary.

## Citation

```bibtex
@inproceedings{
    zhang2026objectcentric,
    title={Object-Centric World Models from Few-Shot Annotations for Sample-Efficient Reinforcement Learning},
    author={Weipu Zhang and Adam Jelley and Trevor McInroe and Amos Storkey and Gang Wang},
    booktitle={The Fourteenth International Conference on Learning Representations},
    year={2026},
    url={https://openreview.net/forum?id=qmEyJadwHA}
}
```
