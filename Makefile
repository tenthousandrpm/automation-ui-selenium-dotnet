BROWSERS ?= chrome
FILTER ?=
CATEGORY ?=

_FILTER = $(if $(CATEGORY),TestCategory=$(CATEGORY),$(FILTER))

.PHONY: test test-local

# Both commands run every browser, even after one fails, and exit with an error if any failed.
# Each browser has its own folder in reports/.

# Runs in Docker, as the current user so that the reports are not owned by root.
# The test site runs in Docker too, unless BASEURL points to another one.
# --build makes sure it is the version in docker-compose.yml.
test:
	@if [ -z "$$BASEURL" ] && ! docker compose up -d --build --wait site; then \
		docker compose stop site; \
		echo "--- The test site didn't start, so no tests ran ---"; exit 1; \
	fi; \
	failed=; \
	for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser ---"; \
		mkdir -p reports/$$browser; \
		docker compose up -d --wait $$browser \
			&& BROWSER=$$browser docker compose run --build --rm --user "$$(id -u):$$(id -g)" tests \
				$(if $(_FILTER),--filter "$(_FILTER)") \
			|| failed="$$failed $$browser"; \
		docker compose stop $$browser; \
	done; \
	if [ -z "$$BASEURL" ]; then docker compose stop site; fi; \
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
