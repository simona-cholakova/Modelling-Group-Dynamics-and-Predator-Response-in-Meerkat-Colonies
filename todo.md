

## Todo List

- **test run!**

- setup instructions in `README.md`
	- so others can try to run it themselves

- simplify Call / make it realistic
	- remove `callerId` - it can be done in the method in Meerkat, doesn't have to be stored in call
	- remove `joined` - it doesn't apply to every call, only for quorums
	- remove `direction` - kinda unrealistic, instead infer it from position

- research question
	- other researches in `Kalahari Meerkat Project`
	- maybe send an email to ask authors what they think?

- extra states for predator
	- reaction to being mobbed

- transitions

- energy used by states in a meaningful way
	- currently thinking as a transition condition
	- but can also use it to impact speed

- food with probabilities?
	- instead of having a discrete food objects
	- an area has a probability for success in finding food
	- prob. decreases when a meerkat(s) find food
	- increases when no food is found for a while
	- it can also have some decay rate, to model life-death cycle of the food as well


- sound physics
	- distance - if too far can't receive call
		- fuzzy logic?
		- don't force it though if the simple discrete logic works fine/better
	- blockages in between?
