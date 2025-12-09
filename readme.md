This is a for fun hobby project

What I want to achieve:
Rust trains generate data every tick
tick can be every x seconds? maybe even variable per train
poc: write to ddb docker container
eventually queue events in rabbitmq
lock intersections to avoid crashing
slow down for locked intersections 
slow down for (sharp) corners

API event sourcing 
create routes
create stations
create trains
create wagons and stuff
intersections?
load train
unload train
attach/remove wagons


ddb: 2 tables
- meta data
- live generated train data

Live map UI
html + websockets maybe? infinite 2d grid

2040