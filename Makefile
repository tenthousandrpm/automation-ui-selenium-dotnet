BROWSERS ?= chrome
FILTER ?=
CATEGORY ?=

_FILTER = $(if $(CATEGORY),TestCategory=$(CATEGORY),$(FILTER))

.PHONY: test test-local

# Both commands run every browser, even after one fails, and exit with an error if any failed.
# Each browser has its own folder in reports/.

# Runs in Docker, as the current user so that the reports are not owned by root.
# The test site runs in Docker too. --build makes sure it is the version in docker-compose.yml.
test:
	@failed=; \
	for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser ---"; \
		mkdir -p reports/$$browser; \
		docker compose up -d --build --wait site $$browser \
			&& BROWSER=$$browser docker compose run --build --rm --user "$$(id -u):$$(id -g)" tests \
				$(if $(_FILTER),--filter "$(_FILTER)") \
			|| failed="$$failed $$browser"; \
		docker compose stop $$browser; \
	done; \
	docker compose stop site; \
	if [ -n "$$failed" ]; then echo "--- Failed in:$$failed ---"; exit 1; fi

# Runs on this machine: needs the .NET 8 SDK and the browser.
test-local:
	@failed=; \
	for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser (local) ---"; \
		BROWSER=$$browser REPORTSDIR="$(CURDIR)/reports/$$browser" \
			dotnet test src/AutomationUISelenium/AutomationUISelenium.csproj \
			--logger "trx;LogFileName=results.trx" --results-directory reports/$$browser \
			$(if $(_FILTER),--filter "$(_FILTER)") \
			|| failed="$$failed $$browser"; \
	done; \
	if [ -n "$$failed" ]; then echo "--- Failed in:$$failed ---"; exit 1; fi
