BROWSERS ?= chrome
FILTER ?=

.PHONY: test test-docker

test:
	@for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser ---"; \
		BROWSER=$$browser dotnet test src/AutomationUISelenium/AutomationUISelenium.csproj \
			--logger "trx;LogFileName=results.trx" --results-directory reports \
			$(if $(FILTER),--filter "$(FILTER)"); \
	done

test-docker:
	@for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser (docker) ---"; \
		docker compose up -d --wait $$browser; \
		BROWSER=$$browser docker compose run --rm tests \
			$(if $(FILTER),--filter "$(FILTER)"); \
		docker compose stop $$browser; \
	done
